using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using ExpiraDa.Inventory.Infrastructure.DependencyInjection;
using ExpiraDa.Notifications.Infrastructure.DependencyInjection;
using ExpiraDa.Users.Infrastructure.DependencyInjection;
using ExpiraDa.WebApi.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Mvc;

namespace ExpiraDa.WebApi;

/// <summary>Configures and starts the ExpiraDa HTTP API host.</summary>
public class Program
{
    /// <summary>Runs the web application.</summary>
    /// <param name="args">Command-line arguments passed to the host.</param>
    public static async Task Main(string[] args)
    {
        LoadDotEnv();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.Services.AddUsersModule(builder.Configuration);
        builder.Services.AddInventoryModule(builder.Configuration);
        builder.Services.AddNotificationsModule(builder.Configuration);
        builder.Services.AddControllers().AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        if (!builder.Environment.IsDevelopment() && allowedOrigins.Any(origin => origin.Contains('*', StringComparison.Ordinal)))
        {
            throw new InvalidOperationException("Wildcard CORS origins are not allowed outside Development.");
        }
        if (allowedOrigins.Any(origin => !Uri.TryCreate(origin, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
        {
            throw new InvalidOperationException("Every Cors:AllowedOrigins entry must be an absolute HTTP or HTTPS origin.");
        }
        builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
        {
            if (allowedOrigins.Length > 0)
            {
                policy.WithOrigins(allowedOrigins.Select(origin => origin.TrimEnd('/')).ToArray());
            }
            policy.AllowAnyHeader().AllowAnyMethod();
        }));
        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.ContentType = "application/problem+json";
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = "Too many requests",
                    Detail = "Please wait before trying this authentication endpoint again."
                }, cancellationToken);
            };
            options.AddPolicy("auth-login", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
            options.AddPolicy("auth-register", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
            options.AddPolicy("auth-email-verification", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
        });
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddAuthorization();

        var jwtSecretKey = builder.Configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("Configuration value 'Jwt:SecretKey' is required.");
        if (Encoding.UTF8.GetByteCount(jwtSecretKey) < 32)
        {
            throw new InvalidOperationException("Configuration value 'Jwt:SecretKey' must contain at least 32 UTF-8 bytes.");
        }

        var jwtIssuer = builder.Configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("Configuration value 'Jwt:Issuer' is required.");
        var jwtAudience = builder.Configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("Configuration value 'Jwt:Audience' is required.");
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtAudience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "ExpiraDa API", Version = "v1" });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Enter a JWT access token. The Bearer prefix is added automatically.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
            });

            IncludeXmlCommentsIfPresent(options, typeof(Program).Assembly.GetName().Name!);
            IncludeXmlCommentsIfPresent(options, "ExpiraDa.Users.Application");
            IncludeXmlCommentsIfPresent(options, "ExpiraDa.Inventory.Application");
        });

        var app = builder.Build();

        if (app.Environment.IsDevelopment() || builder.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
        {
            await app.Services.MigrateUsersDatabaseAsync();
            await app.Services.MigrateInventoryDatabaseAsync();
            await app.Services.MigrateNotificationsDatabaseAsync();
        }

        // Configure the HTTP request pipeline.
        app.UseExceptionHandler();
        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseRouting();
        app.UseCors("Frontend");
        app.UseRateLimiter();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();
    }

    private static void LoadDotEnv()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, ".env"))) directory = directory.Parent;
        if (directory is null) return;

        foreach (var line in File.ReadLines(Path.Combine(directory.FullName, ".env")))
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith('#')) continue;
            var separator = trimmed.IndexOf('=');
            if (separator <= 0) continue;
            var key = trimmed[..separator].Trim();
            var value = trimmed[(separator + 1)..].Trim();
            if (value.Length >= 2 && ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
                value = value[1..^1];

            var configurationKey = key.ToUpperInvariant() switch
            {
                "EMAIL_VERIFICATION_REQUIRED" => "Authentication__RequireEmailVerification",
                "SMTP_HOST" => "Smtp__Host",
                "SMTP_PORT" => "Smtp__Port",
                "SMTP_USERNAME" => "Smtp__Username",
                "SMTP_PASSWORD" => "Smtp__Password",
                "SMTP_SENDER_EMAIL" => "Smtp__SenderEmail",
                "SMTP_SENDER_NAME" => "Smtp__SenderName",
                "SMTP_SECURITY" => "Smtp__Security",
                "SMTP_TIMEOUT_MILLISECONDS" => "Smtp__TimeoutMilliseconds",
                "VAPID_PUBLIC_KEY" => "Vapid__PublicKey",
                "VAPID_PRIVATE_KEY" => "Vapid__PrivateKey",
                "VAPID_SUBJECT" => "Vapid__Subject",
                "NOTIFICATIONS_EXPIRATION_CHECK_ENABLED" => "Notifications__ExpirationCheck__Enabled",
                "NOTIFICATIONS_EXPIRATION_CHECK_INTERVAL_MINUTES" => "Notifications__ExpirationCheck__IntervalMinutes",
                _ => key
            };
            if (Environment.GetEnvironmentVariable(key) is null && Environment.GetEnvironmentVariable(configurationKey) is null)
                Environment.SetEnvironmentVariable(configurationKey, value);
        }
    }

    private static void IncludeXmlCommentsIfPresent(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options, string assemblyName)
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{assemblyName}.xml");
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
        }
    }
}
