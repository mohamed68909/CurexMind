using CurexMind.API;
using CurexMind.API.Middlewares;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CurexMind.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddDependansiesServices(builder.Configuration);

            
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:3000",          // Next.js App
                            "http://127.0.0.1:3000",          // Next.js App IP
                            "http://localhost:5173",          // Local React Vite
                            "http://127.0.0.1:5173",          // Local React Vite IP
                            "http://127.0.0.1:5500",          // Local Live Server
                            "http://localhost:5000",          // Local HTTP
                            "http://localhost:5252",          // Local API
                            "https://mohamed68909.github.io", // GitHub Pages
                            "https://CurexMind.netlify.app")  // Netlify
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
                    // Use X-Forwarded-For header if available (handles reverse proxies and test isolation)
                    var ip = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                        ?? httpContext.Connection.RemoteIpAddress?.ToString()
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

            
            app.UseSwagger();
            app.UseSwaggerUI();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            app.UseCors("AllowFrontend");

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}