using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Fitmino.API.Infrastructure;
using Fitmino.Application.Abstractions;
using Fitmino.Application.Abstractions.Security;
using Fitmino.Application.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Fitmino.API;

public static class DependencyInjection
{
    private const string FrontendCors = "FrontendCors";

    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration config
    )
    {
        services.AddMemoryCache();

        var cors =
            config.GetSection(CorsOptions.SectionName).Get<CorsOptions>()
            ?? throw new InvalidOperationException("AllowedOrigins configuration is missing.");

        services.AddCors(options =>
            options.AddPolicy(
                FrontendCors,
                policy =>
                    policy
                        .WithOrigins(cors.AllowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
            )
        );

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders =
                ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });

        services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";

            options.Cookie.Name = "XSRF-TOKEN";
            options.Cookie.HttpOnly = false;
            options.Cookie.SameSite = SameSiteMode.None;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        });

        services.AddScoped<CookieAntiforgeryFilter>();
        services
            .AddControllers(options =>
            {
                options.Filters.AddService<CookieAntiforgeryFilter>();
            })
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())
            );

        var jwt =
            config.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("Jwt configuration is missing.");
        if (
            string.IsNullOrWhiteSpace(jwt.Issuer)
            || string.IsNullOrWhiteSpace(jwt.Audience)
            || string.IsNullOrWhiteSpace(jwt.SigningKey)
            || Encoding.UTF8.GetByteCount(jwt.SigningKey) < 32
            || jwt.AccessTokenMinutes <= 0
            || jwt.RefreshTokenDays <= 0
        )
            throw new InvalidOperationException(
                "Jwt configuration is invalid. Use a signing key of at least 32 UTF-8 bytes and positive token lifetimes."
            );

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.IncludeErrorDetails = config.GetValue<bool>(
                    "Authentication:IncludeErrorDetails"
                );
                options.RequireHttpsMetadata = true;
                options.SaveToken = false;
                options.MapInboundClaims = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.SigningKey)
                    ),
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        // Prefer an explicit Bearer header for API clients/Swagger; otherwise use the browser cookie.
                        if (
                            string.IsNullOrWhiteSpace(
                                context.Request.Headers.Authorization.ToString()
                            ) && context.Request.Cookies.TryGetValue("access_token", out var token)
                        )
                            context.Token = token;
                        return Task.CompletedTask;
                    },
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(
                "ai",
                httpContext =>
                {
                    var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var key =
                        userId ?? httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        key,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                            AutoReplenishment = true,
                        }
                    );
                }
            );
            options.AddPolicy(
                "auth",
                httpContext =>
                {
                    var key = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(
                        key,
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 60,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                            AutoReplenishment = true,
                        }
                    );
                }
            );
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition(
                "bearer",
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste a valid access JWT.",
                }
            );
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = [],
            });
        });
        //services.AddProblemDetails();
        return services;
    }

    public static WebApplication UseInPipeline(this WebApplication app)
    {
        app.UseForwardedHeaders();
        if (app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseExceptionHandler(errorApp =>
        {
            // The handler resets response headers, so re-apply CORS or the browser hides the 503 body.
            errorApp.UseCors(FrontendCors);
            errorApp.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                var (status, message) = exception switch
                {
                    UnauthorizedAccessException => (
                        StatusCodes.Status401Unauthorized,
                        "Unauthorized."
                    ),
                    AiCoachException ex => (StatusCodes.Status503ServiceUnavailable, ex.Message),
                    HttpRequestException => (
                        StatusCodes.Status503ServiceUnavailable,
                        "The AI coach is temporarily unavailable. Please try again."
                    ),
                    _ => (StatusCodes.Status500InternalServerError, "Something went wrong."),
                };
                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(new { message });
            });
        });
        app.UseRouting();
        app.UseCors(FrontendCors);
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();
        app.MapControllers();
        return app;
    }
}
