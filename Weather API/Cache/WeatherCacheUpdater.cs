using Weather_API.Models;
using Weather_API.Nomalizers;
using Weather_API.Providers;
using Weather_API.Resolvers;
using Weather_API.Services;

namespace Weather_API.Cache
{
    public class WeatherCacheUpdater
    {
        private readonly ICityResolver _cityResolver;
        private readonly IWeatherProvider _openMeteoProvider;
        private readonly CityNormalizer _normalizer;
        private readonly ILogger<WeatherCacheUpdater> _logger;
        private readonly WeatherCache _weatherCache;

        public WeatherCacheUpdater(
            ICityResolver cityResolver,
            IWeatherProvider openMeteoProvider,
            CityNormalizer normalizer,
            ILogger<WeatherCacheUpdater> logger,
            WeatherCache weatherCache)
        {
            _cityResolver = cityResolver;
            _openMeteoProvider = openMeteoProvider;
            _normalizer = normalizer;
            _logger = logger;
            _weatherCache = weatherCache;
        }

        public async Task<ForecastDailyResult> RefreshDailyAsync(
            string city,
            DateOnly date)
        {
            _logger.LogInformation("Cache updating: city {City} date {Date}", city, date);
            var location = await _cityResolver.ResolveCityAsync(city);
            var weatherForecast = await _openMeteoProvider.GetByCoordsAsync(location.Coordinate, date);

            var provider = _openMeteoProvider.Source;
            var cityNormilized = _normalizer.Normalize(city);

            ForecastDailyResult forecastDailyResult = new ForecastDailyResult
            {
                Location = location,
                WeatherForecast = weatherForecast,
                FetchedAt = DateTimeOffset.UtcNow,
                Source = _openMeteoProvider.Source
            };
            _weatherCache.SetDaily(provider, cityNormilized, date, forecastDailyResult);
            return forecastDailyResult;
        }

        public async Task<ForecastWeekResult> RefreshWeekAsync(
            string city)
        {
            _logger.LogInformation("Cache updating: city {City}", city);
            var location = await _cityResolver.ResolveCityAsync(city);
            var weatherForecast = await _openMeteoProvider.Get7DaysByCoordsAsync(location.Coordinate);
            DateOnly dateNow = DateOnly.FromDateTime(DateTime.UtcNow);

            var provider = _openMeteoProvider.Source;
            var cityNormilized = _normalizer.Normalize(city);

            ForecastWeekResult forecastWeekResult = new ForecastWeekResult
            {
                Location = location,
                days = weatherForecast,
                FetchedAt = DateTimeOffset.UtcNow,
                Source = _openMeteoProvider.Source
            };

            _weatherCache.SetWeek(provider, cityNormilized, dateNow, forecastWeekResult);
            return forecastWeekResult;
        }
    }
}
