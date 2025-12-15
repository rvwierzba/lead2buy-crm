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


// Se estiver rodando via EF CLI, NÃO carregue o .env
var isEfCli = AppDomain.CurrentDomain.FriendlyName == "ef";
if (isEfCli)
{
    Environment.SetEnvironmentVariable("DB_CONNECTION", null);

    Environment.SetEnvironmentVariable("JWT_KEY", "dummy-key");
    Environment.SetEnvironmentVariable("JWT_ISSUER", "dummy");
    Environment.SetEnvironmentVariable("JWT_AUDIENCE", "dummy");
}else{
    
    // ------------------------------------------------------
    // ✅ Carrega variáveis de ambiente (.env) se existir
    // ------------------------------------------------------
    Env.Load();
}


var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------
// ✅ CONFIGURAÇÃO DO BANCO (Postgres)
// ------------------------------------------------------
var envDbConnection = Environment.GetEnvironmentVariable("DB_CONNECTION");

var connectionString =
    isEfCli
        ? builder.Configuration.GetConnectionString("DefaultConnection")
        : (!string.IsNullOrWhiteSpace(envDbConnection)
            ? envDbConnection
            : (builder.Environment.IsDevelopment()
                ? builder.Configuration.GetConnectionString("DefaultConnection")
                : builder.Configuration.GetConnectionString("DockerConnection")));

if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("String de conexão não configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// ------------------------------------------------------
// ✅ CONFIGURAÇÃO DO REDIS
// ------------------------------------------------------
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var redisEnv = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
    var redisConfig = !string.IsNullOrEmpty(redisEnv)
        ? redisEnv
        : builder.Configuration.GetConnectionString("Redis") ?? "lead2buy-redis:6379";

    return ConnectionMultiplexer.Connect(redisConfig);
});

// ------------------------------------------------------
// ✅ REGISTRO DE SERVIÇOS
// ------------------------------------------------------
builder.Services.AddSignalR();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("OllamaClient", client =>
{
    client.BaseAddress = new Uri("http://ollama:11434");
});

// Hosted services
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
builder.Services.AddScoped<ILeadImportService, LeadImportService>();

// ------------------------------------------------------
// ✅ CONTROLLERS + JSON
// ------------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // Configurações adicionais se necessário
    });

// ------------------------------------------------------
// ✅ CORS
// ------------------------------------------------------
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

// ------------------------------------------------------
// ✅ AUTENTICAÇÃO JWT
// ------------------------------------------------------
var jwtSecret = Environment.GetEnvironmentVariable("JWT_KEY")
    ?? throw new InvalidOperationException("JWT_KEY não configurada.");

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
        options.RequireHttpsMetadata = false;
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

        // JWT via query para WebSockets/SignalR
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

// ------------------------------------------------------
// ✅ SWAGGER
// ------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Lead2Buy API",
        Version = "v1",
        Description = "API do Lead2Buy"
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

// ------------------------------------------------------
// ✅ BUILD DO APP
// ------------------------------------------------------
var app = builder.Build();

// ------------------------------------------------------
// ✅ AUTO‑MIGRATE (NUNCA APAGA DADOS)
// ------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // ✅ garante que o schema está atualizado
}

// ------------------------------------------------------
// ✅ PIPELINE HTTP
// ------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("Default");

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

// Health check
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    time = DateTime.UtcNow
}));

// ------------------------------------------------------
// ✅ RUN
// ------------------------------------------------------
app.Urls.Clear();
app.Urls.Add("http://0.0.0.0:8080");

app.Run();
