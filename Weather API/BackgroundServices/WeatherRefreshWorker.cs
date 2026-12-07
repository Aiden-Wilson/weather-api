using Weather_API.Cache;
using Weather_API.Models.Enums;

namespace Weather_API.BackgroundServices
{
    public class WeatherRefreshWorker : BackgroundService
    {
        private readonly IWeatherRefreshQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<WeatherRefreshWorker> _logger;

        public WeatherRefreshWorker(IWeatherRefreshQueue queue, IServiceScopeFactory factory, ILogger<WeatherRefreshWorker> logger)
        {
            _queue = queue;
            _scopeFactory = factory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                WeatherRefreshRequest? request = null;
                try
                {
                    request = await _queue.DequeueAsync(stoppingToken);

                    await using var scope = _scopeFactory.CreateAsyncScope();

                    var updater = scope.ServiceProvider.GetRequiredService<WeatherCacheUpdater>();

                    switch (request.EndpointType)
                    {
                        case WeatherEndpointType.Day:
                            await updater.RefreshDailyAsync(request.City, request.Date);
                            break;
                        case WeatherEndpointType.Week:
                            await updater.RefreshWeekAsync(request.City);
                            break;
                        default:
                            throw new InvalidOperationException("Unknown weather endpoint");
                    }
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Background weather cache refresh failed");
                }
                finally
                {
                    if (request is not null)
                    {
                        _queue.MarkCompleted(request);
                    }
                }
            }
        }
    }
}
