using System.Text;
using System.Security.Claims;
using DotNetEnv;
using Lead2Buy.API.Data;
using Lead2Buy.API.Hubs;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;

Env.Load(); // Carrega variáveis de ambiente do .env se existir

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// Configurações de conexão
// ---------------------------
var connectionString = builder.Environment.IsDevelopment()
    ? builder.Configuration.GetConnectionString("DefaultConnection")
    : builder.Configuration.GetConnectionString("DockerConnection");

if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("String de conexão não configurada. Verifique DefaultConnection/DockerConnection.");

// ---------------------------
// Serviços
// ---------------------------

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// SignalR
builder.Services.AddSignalR();

// Redis multiplexer
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var redisEnv = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
    var redisConfig = !string.IsNullOrEmpty(redisEnv)
        ? redisEnv
        : builder.Configuration.GetConnectionString("Redis") ?? "lead2buy-redis:6379";

    return ConnectionMultiplexer.Connect(redisConfig);
});

// HttpClient(s)
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("OllamaClient", client =>
{
    client.BaseAddress = new Uri("http://ollama:11434");
});

// Hosted services (background jobs)
builder.Services.AddHostedService<OcrProcessingService>();

// Application services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IContactsService, ContactsService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ILeadsService, LeadsService>();
builder.Services.AddScoped<INetworkService, NetworkService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IInsightsService, InsightsService>();
builder.Services.AddScoped<IMetricsService, MetricsService>();
builder.Services.AddScoped<IIntegrationsService, IntegrationsService>();
builder.Services.AddScoped<IChatbotService, ChatbotService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICampaignService, CampaignService>();

// Controllers
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // Ajustes de JSON se necessário (camelCase já é padrão no System.Text.Json)
        // opts.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// CORS (liberal por enquanto; em produção, restrinja ao domínio do frontend)
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("Default", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ---------------------------
// Autenticação e Autorização (JWT)
// ---------------------------
var jwtSecret = Environment.GetEnvironmentVariable("JWT_KEY");
if (string.IsNullOrEmpty(jwtSecret))
    throw new InvalidOperationException("JWT_KEY não configurada.");

var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // atrás de TLS no Nginx
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            ValidateIssuer = !string.IsNullOrEmpty(jwtIssuer),
            ValidIssuer = jwtIssuer,

            ValidateAudience = !string.IsNullOrEmpty(jwtAudience),
            ValidAudience = jwtAudience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2),

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.Name
        };

        // Permitir JWT via query (access_token) para WebSockets/SignalR
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs/notifications"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireAssertion(ctx =>
            ctx.User.IsInRole("Admin") || ctx.User.IsInRole("admin")));
});

// ---------------------------
// Swagger (API docs)
// ---------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Lead2Buy API",
        Version = "v1",
        Description = "API do Lead2Buy (Auth, Dashboard, Hubs, Serviços)."
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Informe o token JWT usando Bearer",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

// ---------------------------
// Build app
// ---------------------------
var app = builder.Build();

// ---------------------------
// Pipeline HTTP
// ---------------------------

// Erros detalhados em dev
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// CORS
app.UseCors("Default");

// Swagger sempre disponível (opcionalmente condicionar por ambiente)
app.UseSwagger();
app.UseSwaggerUI();

// HTTPS redirection (a API está atrás de Nginx com TLS; manter para coerência)
app.UseHttpsRedirection();

// AuthN/AuthZ
app.UseAuthentication();
app.UseAuthorization();

// ---------------------------
// Endpoints
// ---------------------------
app.MapControllers();

// Hubs SignalR
app.MapHub<NotificationHub>("/hubs/notifications");

// Health check simples (opcional)
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "ok",
    time = DateTime.UtcNow
}));

// ---------------------------
// Run
// ---------------------------
app.Run();
