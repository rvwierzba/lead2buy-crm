using System.Security.Claims;
using System.Text;
using DotNetEnv;
using Lead2Buy.API.Data;
using Lead2Buy.API.Hubs;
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
    Environment.SetEnvironmentVariable("DB_CONNECTION", null);
    Environment.SetEnvironmentVariable("JWT_KEY", "dummy-key");
    Environment.SetEnvironmentVariable("JWT_ISSUER", "dummy");
    Environment.SetEnvironmentVariable("JWT_AUDIENCE", "dummy");
}
else
{
    Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

#region Database (Postgres / SQLite Demo)

var dbProvider = Environment.GetEnvironmentVariable("DB_PROVIDER")
    ?? builder.Configuration["Database:Provider"];
var envDbConnection = Environment.GetEnvironmentVariable("DB_CONNECTION");

var useSqlite = !isEfCli && (string.Equals(dbProvider, "sqlite", StringComparison.OrdinalIgnoreCase)
    || (builder.Environment.IsDevelopment()
        && string.IsNullOrWhiteSpace(envDbConnection)
        && !string.Equals(dbProvider, "postgres", StringComparison.OrdinalIgnoreCase)));

if (useSqlite)
{
    SQLitePCL.Batteries.Init();
    var sqliteConn = builder.Configuration.GetConnectionString("SqliteConnection")
        ?? "Data Source=lead2buy_demo.db";

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(sqliteConn));
}
else
{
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
}

#endregion

#region Redis (Resilient)

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var redisEnv = Environment.GetEnvironmentVariable("REDIS_CONNECTION");
    var redisConfig = !string.IsNullOrEmpty(redisEnv)
        ? redisEnv
        : builder.Configuration["Redis"] ?? builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";

    var options = ConfigurationOptions.Parse(redisConfig);
    options.AbortOnConnectFail = false;
    options.ConnectTimeout = 1000;
    return ConnectionMultiplexer.Connect(options);
});

#endregion

#region HTTP Client

builder.Services.AddHttpClient();
builder.Services.AddHttpClient("OllamaClient", client =>
{
    client.BaseAddress = new Uri("http://ollama:11434");
});

#endregion

#region Application Services

// 🔥 ESSENCIAL PARA O AuthService FUNCIONAR
builder.Services.AddHttpContextAccessor();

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

builder.Services.AddSignalR();

#region Controllers + JSON

builder.Services
    .AddControllers()
    .AddJsonOptions(opts =>
    {
        // Configurações JSON se precisar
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
    ?? builder.Configuration["JWT_KEY"]
    ?? builder.Configuration["Jwt:Key"]
    ?? (builder.Environment.IsProduction()
        ? throw new InvalidOperationException("JWT_KEY não configurada.")
        : "Lead2Buy-Dev-Fallback-Secret-Key-Min-32-Chars!!");

var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
    ?? builder.Configuration["JWT_ISSUER"]
    ?? builder.Configuration["Jwt:Issuer"];
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
    ?? builder.Configuration["JWT_AUDIENCE"]
    ?? builder.Configuration["Jwt:Audience"];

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

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

#endregion

#region Autorização (Policies)

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireAssertion(ctx =>
            ctx.User.IsInRole("Admin") || ctx.User.IsInRole("admin")));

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

#region Migrations automáticas e Seed

if (!isEfCli)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsSqlite())
    {
        db.Database.EnsureCreated();
    }
    else if (db.Database.IsRelational())
    {
        db.Database.Migrate();
    }

    await DbSeeder.SeedAsync(db);
}

#endregion

#region Pipeline HTTP

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (UnauthorizedAccessException ex)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (KeyNotFoundException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (ArgumentException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
});

app.UseCors("Default");

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationsHub>("/hubs/notifications");

app.MapGet("/api/health", () => Results.Ok(new
{
    status = "Healthy",
    time = DateTime.UtcNow
}));

#endregion

if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")) && args.Length == 0)
{
    app.Urls.Clear();
    app.Urls.Add("http://0.0.0.0:8080");
}

app.Run();

public partial class Program { }
