using CyberCafe.API.Data;
using CyberCafe.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($" Connection String: {connectionString}");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString, sqlServerOptions =>
    {
        sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null
        );
        sqlServerOptions.CommandTimeout(60);
    });

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<MenuService>();

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException(" JWT Secret not configured!");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(" JWT Issuer not configured!");
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(" JWT Audience not configured!");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($" JWT Authentication failed: {context.Exception.Message}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine(" JWT Token validated successfully");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "http://localhost:3001",
                "https://localhost:3000",
                "https://localhost:3001"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowedToAllowWildcardSubdomains();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.WriteIndented = true;
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "QuietSpace API",
        Version = "v1",
        Description = "API для управления коворкингом QuietSpace",
        Contact = new OpenApiContact
        {
            Name = "QuietSpace Support",
            Email = "hello@quietspace.cafe"
        }
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Information);

var app = builder.Build();

Console.WriteLine(" Проверка подключения к базе данных...");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        logger.LogInformation(" Проверка подключения...");
        var canConnect = await context.Database.CanConnectAsync();

        if (!canConnect)
        {
            logger.LogError(" Не удалось подключиться к базе данных!");
            throw new Exception("Database connection failed");
        }

        logger.LogInformation(" Подключение к базе данных успешно!");

        var usersCount = await context.Users.CountAsync();
        var zonesCount = await context.Zones.CountAsync();
        var menuItemsCount = await context.MenuItems.CountAsync();

        logger.LogInformation($" Пользователей в базе: {usersCount}");
        logger.LogInformation($" Зон в базе: {zonesCount}");
        logger.LogInformation($" Позиций меню в базе: {menuItemsCount}");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, " ОШИБКА при подключении к базе данных!");
        logger.LogError($"Детали: {ex.Message}");
        logger.LogError($"Inner Exception: {ex.InnerException?.Message}");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "QuietSpace API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "QuietSpace API - Documentation";
        c.DisplayRequestDuration();
        c.DefaultModelsExpandDepth(-1);
    });

    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowReact");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", async (AppDbContext context) =>
{
    var canConnect = await context.Database.CanConnectAsync();
    var usersCount = canConnect ? await context.Users.CountAsync() : 0;
    var zonesCount = canConnect ? await context.Zones.CountAsync() : 0;

    return Results.Ok(new
    {
        Status = "Running",
        Service = "QuietSpace API",
        Version = "2.0.0",
        Timestamp = DateTime.UtcNow,
        Database = new
        {
            Connected = canConnect,
            Users = usersCount,
            Zones = zonesCount
        },
        Endpoints = new
        {
            Swagger = "/swagger",
            Health = "/health",
            Auth = "/api/Auth",
            Zones = "/api/Zones",
            Bookings = "/api/Bookings",
            Menu = "/api/Menu"
        }
    });
})
.WithName("Root")
.WithTags("System");

app.MapGet("/health", async (AppDbContext context) =>
{
    try
    {
        var canConnect = await context.Database.CanConnectAsync();

        if (canConnect)
        {
            return Results.Ok(new
            {
                Status = "Healthy",
                Database = "Connected",
                Timestamp = DateTime.UtcNow
            });
        }
        else
        {
            return Results.Json(new
            {
                Status = "Unhealthy",
                Database = "Disconnected",
                Timestamp = DateTime.UtcNow
            }, statusCode: 503);
        }
    }
    catch (Exception ex)
    {
        return Results.Json(new
        {
            Status = "Unhealthy",
            Database = "Error",
            Error = ex.Message,
            Timestamp = DateTime.UtcNow
        }, statusCode: 503);
    }
})
.WithName("Health")
.WithTags("System");

Console.WriteLine($" Environment: {app.Environment.EnvironmentName}");
Console.WriteLine($" Доступно на:");
Console.WriteLine($"   • http://localhost:7020");
Console.WriteLine($"   • http://localhost:7020/swagger (Swagger UI)");
Console.WriteLine($"   • http://localhost:7020/health (Health Check)");

app.Run();

Console.WriteLine(" QuietSpace API остановлен");