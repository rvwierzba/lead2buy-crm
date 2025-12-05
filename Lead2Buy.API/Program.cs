using Lead2Buy.API.Data;
using Lead2Buy.API.Hubs;
using Lead2Buy.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using DotNetEnv;
using Microsoft.OpenApi.Models;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// DbContext
var connectionString = builder.Environment.IsDevelopment()
    ? builder.Configuration.GetConnectionString("DefaultConnection")
    : builder.Configuration.GetConnectionString("DockerConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// SignalR
builder.Services.AddSignalR();

// Redis multiplexer (corrigido)
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    // Primeiro tenta pegar da variável de ambiente
    var redisEnv = Environment.GetEnvironmentVariable("REDIS_CONNECTION");

    // Se não tiver, tenta pegar do appsettings
    var redisConfig = !string.IsNullOrEmpty(redisEnv)
        ? redisEnv
        : builder.Configuration.GetConnectionString("Redis") ?? "lead2buy-redis:6379";

    return ConnectionMultiplexer.Connect(redisConfig);
});

// HttpClient (para OCR e IA)
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("OllamaClient");

// Background service de OCR
builder.Services.AddHostedService<OcrProcessingService>();

// Email service
builder.Services.AddScoped<IEmailService, EmailService>();

// Contacts service
builder.Services.AddScoped<IContactsService, ContactsService>();

// Tasks service
builder.Services.AddScoped<ITaskService, TaskService>();

// Leads service
builder.Services.AddScoped<ILeadsService, LeadsService>();

// Network service
builder.Services.AddScoped<INetworkService, NetworkService>();

// Auth service
builder.Services.AddScoped<IAuthService, AuthService>();

// Dashboard service
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Insights service
builder.Services.AddScoped<IInsightsService, InsightsService>();

// Metrics service
builder.Services.AddScoped<IMetricsService, MetricsService>();

// Integrations service
builder.Services.AddScoped<IIntegrationsService, IntegrationsService>();

// Chatbot service
builder.Services.AddScoped<IChatbotService, ChatbotService>();

// Address service
builder.Services.AddScoped<IAddressService, AddressService>();

// Calendar service
builder.Services.AddScoped<ICalendarService, CalendarService>();

// User service
builder.Services.AddScoped<IUserService, UserService>();

// Campaign service
builder.Services.AddScoped<ICampaignService, CampaignService>();

// Controllers e JSON
builder.Services.AddControllers();

// CORS
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("Default", policy =>
    {
        policy
            .AllowAnyOrigin()    // ajuste se precisar restringir
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// JWT via .env
var secret = Environment.GetEnvironmentVariable("JWT_KEY");
if (string.IsNullOrEmpty(secret))
    throw new InvalidOperationException("JWT_KEY não configurada.");

var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

// Autenticação + autorização (inclui mapeamento de role)
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // ajuste para produção se necessário
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = !string.IsNullOrEmpty(issuer),
            ValidIssuer = issuer,
            ValidateAudience = !string.IsNullOrEmpty(audience),
            ValidAudience = audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2),

            // Garantir que o claim de role seja reconhecido
            RoleClaimType = "role",
            NameClaimType = "name"
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Política explícita para Admin (opcional, além de [Authorize(Roles="Admin")])
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

// Swagger + JWT auth
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Lead2Buy API",
        Version = "v1"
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

var app = builder.Build();

app.UseCors("Default");

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Pipeline
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Endpoints
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
