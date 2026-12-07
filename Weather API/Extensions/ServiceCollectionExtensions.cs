using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System.Threading.RateLimiting;
using Weather_API.BackgroundServices;
using Weather_API.Cache;
using Weather_API.DataAccess.Repository;
using Weather_API.Exceptions;
using Weather_API.HealthCheck;
using Weather_API.Mappers;
using Weather_API.Middlewares;
using Weather_API.Models;
using Weather_API.Nomalizers;
using Weather_API.Providers;
using Weather_API.Resolvers;
using Weather_API.Services;

namespace Weather_API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<IWeatherService, WeatherService>();
            services.AddScoped<IStatsService, StatsService>();
            // Adding mappers
            services.AddSingleton<OpenMeteoWeatherMapper>();
            services.AddSingleton<OpenMeteoLocationMapper>();
            services.AddSingleton<WeatherByDateResponseMapper>();
            services.AddSingleton<WeatherByWeekResponseMapper>();

            //Cache 
            services.AddSingleton<WeatherCache>();
            services.AddScoped<WeatherCacheUpdater>();
            services.AddMemoryCache();
            services.AddSingleton<IWeatherRefreshQueue, WeatherRefreshQueue>();

            //Background Service
            services.AddHostedService<WeatherRefreshWorker>();

            //Normalizer
            services.AddSingleton<CityNormalizer>();

            //GlobalExceptionHandler
            services.AddExceptionHandler<GlobalExceptionHandler>();

            //Statisctics
            services.AddScoped<WeatherRequestStatsContext>();
            services.AddScoped<WeatherStatisticsMiddleware>();

            //HealthCheck
            services.AddHealthChecks()
                .AddCheck<DatabaseHealthCheck>(
                    name: "database",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "ready" },
                    timeout: TimeSpan.FromSeconds(3));
            //Регистрирует сервис для формирования стандартных JSON-ответов об ошибках
            services.AddProblemDetails(); //Благодаря AddProblemDetails() клиент обычно получает JSON с HTTP 500 вместо деталей внутренней ошибки

            //External API. Timeouts, Retry, Jitter, RetryDelayMs
            var timeoutSeconds = configuration.GetValue<int>("OpenMeteo:TimeoutSeconds", 5);
            var retryCount = configuration.GetValue<int>("OpenMeteo:RetryCount", 2);
            var userJitter = configuration.GetValue<bool>("OpenMeteo:UseJitter", true);
            var retryDelayMs = configuration.GetValue<int>("OpenMeteo:RetryDelayMs", 200);
            services.AddHttpClient<ICityResolver, CityResolver>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            })
            .AddResilienceHandler("open-meteo-resilience", pipeline =>
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    BackoffType = DelayBackoffType.Exponential,
                    MaxRetryAttempts = retryCount,
                    UseJitter = userJitter,
                    Delay = TimeSpan.FromMilliseconds(retryDelayMs)
                });

                pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    FailureRatio = 0.6,
                    MinimumThroughput = 5,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    BreakDuration = TimeSpan.FromSeconds(30)
                });

                // Прерываем зависшую попытку, чтобы Retry успел до общего таймаута HttpClient.
                pipeline.AddTimeout(TimeSpan.FromSeconds(2));
            });

            services.AddHttpClient<IWeatherProvider, OpenMeteoProvider>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
            })
            .AddResilienceHandler("open-meteo-retry", pipeline =>
            {
                pipeline.AddRetry(new HttpRetryStrategyOptions
                {
                    BackoffType = DelayBackoffType.Exponential,
                    MaxRetryAttempts = retryCount,
                    UseJitter = userJitter,
                    Delay = TimeSpan.FromMilliseconds(retryDelayMs)
                });

                pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    FailureRatio = 0.6,
                    MinimumThroughput = 5,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    BreakDuration = TimeSpan.FromSeconds(30)
                });

                // Прерываем зависшую попытку, чтобы Retry успел до общего таймаута HttpClient.
                pipeline.AddTimeout(TimeSpan.FromSeconds(2));
            });

            //Rate Limiting
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("per-ip", context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 60,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0,
                            AutoReplenishment = true
                        }));
            });

            services.AddScoped<IRequestRepository, RequestRepository>();
            services.AddControllers();

            return services;
        }
    }
}
