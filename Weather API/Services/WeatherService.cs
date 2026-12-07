using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;
using Weather_API.Cache;
using Weather_API.DataAccess.Entities;
using Weather_API.DataAccess.Repository;
using Weather_API.Models;
using Weather_API.Models.Enums;
using Weather_API.Nomalizers;
using Weather_API.Providers;

namespace Weather_API.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IWeatherProvider _openMeteoProvider;
        private readonly CityNormalizer _normalizer;
        private readonly ILogger<WeatherService> _logger;
        private readonly WeatherCache _weatherCache;
        private readonly WeatherCacheUpdater _cacheUpdater;
        private readonly IWeatherRefreshQueue _refreshQueue;
        private readonly WeatherRequestStatsContext _requestStatsContext;

        public WeatherService(
            IWeatherProvider weatherProvider, 
            CityNormalizer normalizer,
            ILogger<WeatherService> logger,
            WeatherCache weatherCache,
            WeatherCacheUpdater cacheUpdater,
            IWeatherRefreshQueue refreshQueue,
            WeatherRequestStatsContext requestStatsContext)
        {
            _openMeteoProvider = weatherProvider;
            _normalizer = normalizer;
            _logger = logger;
            _weatherCache = weatherCache;
            _cacheUpdater = cacheUpdater;
            _refreshQueue = refreshQueue;
            _requestStatsContext = requestStatsContext;
        }
        public async Task<ForecastDailyResult> GetWeatherByDateAsync(string city, DateOnly date)
        {
            var stopwatch = Stopwatch.StartNew();
            int elapsedMs;
            string provider = _openMeteoProvider.Source;
            string cityNormalized = _normalizer.Normalize(city);

            bool cacheHit = _weatherCache.TryGetDaily(provider, cityNormalized, date, out ForecastDailyResult? forecastDailyCached);

            if (!cacheHit || forecastDailyCached == null)
            {
                _logger.LogInformation("Cache miss: city {City} date {Date}", city, date);
                var forecastDailyResult =
                    await _cacheUpdater.RefreshDailyAsync(city, date);

                stopwatch.Stop();
                elapsedMs = (int)stopwatch.ElapsedMilliseconds;
                _logger.LogInformation("Time elapsed {ElapsedMs} ms. City: {City}  date: {Date}", elapsedMs, city, date);
                _requestStatsContext.Stats = new WeatherRequestStats
                {
                    CacheHit = false,
                    Date = DateOnly.FromDateTime(forecastDailyResult.WeatherForecast.Date),
                    City = cityNormalized,
                    TimestampUtc = DateTime.UtcNow,
                    LatencyMs = elapsedMs,
                    Endpoint = WeatherEndpointType.Day
                };
                return forecastDailyResult;
            }

            _logger.LogInformation("Cache hit: city {City} date {Date}", city, date);

            bool shouldRefresh = _weatherCache.ShouldRefresh(forecastDailyCached.FetchedAt);
            if (shouldRefresh)
            {
                var request = new WeatherRefreshRequest
                {
                    City = city,
                    Date = date,
                    EndpointType = WeatherEndpointType.Day
                };
                _refreshQueue.TryEnqueue(request);
            }

            stopwatch.Stop();
            elapsedMs = (int)stopwatch.ElapsedMilliseconds;
            _logger.LogInformation("Time elapsed {ElapsedMs} ms. City: {City}  date: {Date}", elapsedMs, city, date);
            _requestStatsContext.Stats = new WeatherRequestStats
            {
                CacheHit = true,
                Date = DateOnly.FromDateTime(forecastDailyCached.WeatherForecast.Date),
                City = cityNormalized,
                TimestampUtc = DateTime.UtcNow,
                LatencyMs = elapsedMs,
                Endpoint = WeatherEndpointType.Day
            };

            return forecastDailyCached;
        }

        public async Task<ForecastWeekResult> Get7DaysWeatherAsync(string city)
        {
            var stopwatch = Stopwatch.StartNew();
            int elapsedMs;
            string provider = _openMeteoProvider.Source;
            string cityNormalized = _normalizer.Normalize(city);
            DateOnly dateNow = DateOnly.FromDateTime(DateTime.UtcNow);

            bool cacheHit = _weatherCache.TryGet7Days(provider, cityNormalized, dateNow, out ForecastWeekResult? forecastWeekCached);

            if (!cacheHit || forecastWeekCached == null)
            {
                _logger.LogInformation("Cache miss: city {City}", city);
                var forecastWeekResult = await _cacheUpdater.RefreshWeekAsync(city);

                stopwatch.Stop();
                elapsedMs = (int)stopwatch.ElapsedMilliseconds;
                _logger.LogInformation("Time elapsed {ElapsedMs} ms. City: {City} ", elapsedMs, city);
                _requestStatsContext.Stats = new WeatherRequestStats
                {
                    CacheHit = false,
                    Date = null,
                    City = cityNormalized,
                    TimestampUtc = DateTime.UtcNow,
                    LatencyMs = elapsedMs,
                    Endpoint = WeatherEndpointType.Week
                };

                return forecastWeekResult;
            }

            _logger.LogInformation("Cache hit: city {City}", city);

            bool shouldRefresh = _weatherCache.ShouldRefresh(forecastWeekCached.FetchedAt);
            if (shouldRefresh)
            {
                var request = new WeatherRefreshRequest
                {
                    City = city,
                    Date = dateNow,
                    EndpointType = WeatherEndpointType.Week
                };
                _refreshQueue.TryEnqueue(request);
            }

            stopwatch.Stop();
            elapsedMs = (int)stopwatch.ElapsedMilliseconds;
            _logger.LogInformation("Time elapsed {ElapsedMs} ms. City: {City} ", elapsedMs, city);
            _requestStatsContext.Stats = new WeatherRequestStats
            {
                CacheHit = true,
                Date = null,
                City = cityNormalized,
                TimestampUtc = DateTime.UtcNow,
                LatencyMs = elapsedMs,
                Endpoint = WeatherEndpointType.Week
            };

            return forecastWeekCached;
        }
    }
}
