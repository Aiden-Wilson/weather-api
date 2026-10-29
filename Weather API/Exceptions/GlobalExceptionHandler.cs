using Microsoft.AspNetCore.Diagnostics;

namespace Weather_API.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {

            var (statusCode, message, ApiName) = exception switch
            {
                CityNotFoundException => (404, "City not found", "Open-Meteo Geocoding API"),
                ExternalApiException ex => (502, "Upstream unavailable", ex.ApiName),
                _ => (500, "Internal server error", "")
            };

            await Results.Problem(
                statusCode: statusCode,
                title: message
            ).ExecuteAsync(context);

            return true;
        }
    }
}
