using CurexMind.API;
using CurexMind.API.Middlewares;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using QuestPDF.Infrastructure;
using System.Text.Json;

namespace CurexMind.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDependansiesServices(builder.Configuration);
            builder.Services.AddResponseCompression(options => options.EnableForHttps = true);

            
            var allowedOrigins = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "http://localhost:3000",          // Next.js App
                "http://127.0.0.1:3000",          // Next.js App IP
                "http://localhost:5173",          // Local React Vite
                "http://127.0.0.1:5173",          // Local React Vite IP
                "http://127.0.0.1:5500",          // Local Live Server
                "http://localhost:5000",          // Local HTTP
                "http://localhost:5252",          // Local API
                "https://mohamed68909.github.io", // GitHub Pages
                "https://CurexMind.netlify.app",  // Netlify
                "https://curex-mind.vercel.app"   // Vercel Production
            };

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .SetIsOriginAllowed(origin =>
                        {
                            if (allowedOrigins.Contains(origin))
                                return true;

                            if (Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
                                uri.Scheme == Uri.UriSchemeHttps &&
                                uri.Host.EndsWith(".vercel.app", StringComparison.OrdinalIgnoreCase) &&
                                uri.Host.StartsWith("curex-mind", StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
                            }

                            return false;
                        })
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
            builder.Services.AddRateLimiter(options =>
            {
                options.OnRejected = async (context, cancellationToken) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.ContentType = "application/problem+json";

                    var correlationId = context.HttpContext.Response.Headers["X-Correlation-ID"].FirstOrDefault()
                        ?? context.HttpContext.Items["X-Correlation-ID"]?.ToString()
                        ?? Guid.NewGuid().ToString();

                    var problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Too Many Requests",
                        Detail = "Too many requests. Please try again later.",
                        Instance = context.HttpContext.Request.Path,
                        Type = "https://httpstatuses.com/429"
                    };
                    problem.Extensions["correlationId"] = correlationId;
                    problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                    var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                    await context.HttpContext.Response.WriteAsync(json, cancellationToken);
                };

                options.AddPolicy("AuthLimiter", httpContext =>
                {
                    // Use actual connection IP — never trust X-Forwarded-For from untrusted proxies
                    var ip = httpContext.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: ip,
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        });
                });
            });
            var app = builder.Build();

            app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            app.UseResponseCompression();

            // Security headers
            app.Use(async (context, next) =>
            {
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
                await next();
            });

            // Gate Swagger to development only
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            app.UseCors("AllowFrontend");

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHub<CurexMind.API.Hubs.QueueDisplayHub>("/hubs/live-queue");

            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CurexMind.API.Data.ApplicationDbContext>();
                CurexMind.API.Helpers.DbSeeder.EnsureCoreDataAsync(dbContext).GetAwaiter().GetResult();
            }

            app.Run();
        }
    }
}