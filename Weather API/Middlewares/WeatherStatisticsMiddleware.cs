using Weather_API.DataAccess.Repository;
using Weather_API.Models;

namespace Weather_API.Middlewares
{
    public class WeatherStatisticsMiddleware : IMiddleware
    {
        private readonly IRequestRepository _repository;
        private readonly WeatherRequestStatsContext _requestStatsContext;
        private readonly ILogger<WeatherStatisticsMiddleware> _logger;
        public WeatherStatisticsMiddleware(IRequestRepository repository, WeatherRequestStatsContext requestStatsContext, ILogger<WeatherStatisticsMiddleware> logger)
        {
            _repository = repository;
            _requestStatsContext = requestStatsContext;
            _logger = logger;
        }


        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await next(context);

            if (context.Request.Path.StartsWithSegments("/api/weather"))
            {
                var stats = _requestStatsContext.Stats;

                if (stats is null)
                    return;

                var statusCode = context.Response.StatusCode;

                if (statusCode != 200 && statusCode != 304)
                    return;

                stats.StatusCode = context.Response.StatusCode;
                try
                {
                    await _repository.SaveStatsAsync(stats);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to save weather request statistics");
                }
            }
        }   
    }
}
