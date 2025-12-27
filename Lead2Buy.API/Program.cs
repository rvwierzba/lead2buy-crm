using System.Security.Claims;
using System.Text;
using DotNetEnv;
using Lead2Buy.API.Data;
using Lead2Buy.API.Services.Interfaces;
using Lead2Buy.API.Services.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;

var isEfCli = AppDomain.CurrentDomain.FriendlyName == "ef";

if (isEfCli)
{
    // Quando rodar comandos do EF (migrations), usamos configs dummy
    Environment.SetEnvironmentVariable("DB_CONNECTION", null);

    Environment.SetEnvironmentVariable("JWT_KEY", "dummy-key");
    Environment.SetEnvironmentVariable("JWT_ISSUER", "dummy");
    Environment.SetEnvironmentVariable("JWT_AUDIENCE", "dummy");
}
else
{
    // Carrega variáveis do .env se existir
    Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

#region Database (Postgres)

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

#endregion

#region Redis

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var redisEnv = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
    var redisConfig = !string.IsNullOrEmpty(redisEnv)
        ? redisEnv
        : builder.Configuration.GetConnectionString("Redis") ?? "lead2buy-redis:6379";

    return ConnectionMultiplexer.Connect(redisConfig);
});

#endregion

#region HTTP Client

builder.Services.AddHttpClient();
builder.Services.AddHttpClient("OllamaClient", client =>
{
    client.BaseAddress = new Uri("http://ollama:11434");
});

// Se no futuro você recriar serviços hosted, adiciona aqui
// builder.Services.AddHostedService<AlgumHostedService>();

#endregion

#region Application Services

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILeadService, LeadService>();
builder.Services.AddScoped<IActionService, ActionService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IActionCompletionService, ActionCompletionService>();
builder.Services.AddScoped<ISourceService, SourceService>();
builder.Services.AddScoped<IOpportunityService, OpportunityService>();
builder.Services.AddScoped<IConvertedClientService, ConvertedClientService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IGoalService, GoalService>();
builder.Services.AddScoped<IGoalAuditService, GoalAuditService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();

#endregion

#region Controllers + JSON

builder.Services
    .AddControllers()
    .AddJsonOptions(opts =>
    {
        // Configurações JSON se precisar (nullable, enums como string etc.)
        // opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

#endregion

#region CORS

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

#endregion

#region Autenticação JWT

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

        // Removemos o trecho que dependia do /hubs/notifications
        // Se no futuro você reativar SignalR, volta a lógica aqui.
    });

#endregion

#region Autorização (Policies)

builder.Services.AddAuthorization(options =>
{
    // AdminOnly: usado para Responsáveis, BI, Configurações, cadastro de admin, etc.
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireAssertion(ctx =>
            ctx.User.IsInRole("Admin") || ctx.User.IsInRole("admin")));

    // UserOrAdmin: usado para Dashboard, Contatos, Calendário, Ações etc.
    options.AddPolicy("UserOrAdmin", policy =>
        policy.RequireAssertion(ctx =>
            ctx.User.IsInRole("Admin") ||
            ctx.User.IsInRole("admin") ||
            ctx.User.IsInRole("User") ||
            ctx.User.IsInRole("user")));
});

#endregion

#region Swagger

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

#endregion

var app = builder.Build();

#region Migrations automáticas

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

#endregion

#region Pipeline HTTP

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

// Removido: app.MapHub<NotificationHub>("/hubs/notifications");

// Health check
app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    time = DateTime.UtcNow
}));

#endregion

// URL de escuta (Docker/VPS)
app.Urls.Clear();
app.Urls.Add("http://0.0.0.0:8080");

app.Run();

// Necessário para WebApplicationFactory em testes
public partial class Program { }
