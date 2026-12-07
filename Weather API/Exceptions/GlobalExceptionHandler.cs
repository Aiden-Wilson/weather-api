using Microsoft.AspNetCore.Diagnostics;

namespace Weather_API.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {

            var (statusCode, message, ApiName) = exception switch
            {
                CityNotFoundException ex => (404, ex.Message, ex.ApiName),
                ExternalApiException ex => (502, "Upstream unavailable", ex.ApiName),
                UnsupportedWeatherDateException ex => (400, ex.Message, ex.ApiName),
                _ => (500, "Internal server error", "")
            };

            var logLevel = statusCode >= 500
                ? LogLevel.Error
                : LogLevel.Warning;

            _logger.Log(
                logLevel,
                exception,
                "Request {Path} failed with {StatusCode}. API: {ApiName}",
                context.Request.Path,
                statusCode,
                ApiName);

            await Results.Json(
                new {error = message},
                statusCode: statusCode
            ).ExecuteAsync(context);

            return true;
        }
    }
}
