using Microsoft.Extensions.Caching.Memory;
using Weather_API.Models;
using Weather_API.Nomalizer;
using Weather_API.Providers;
using Weather_API.Resolvers;

namespace Weather_API.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly ICityResolver _cityResolver;
        private readonly IWeatherProvider _openMeteoProvider;
        private readonly IMemoryCache _cache;
        private readonly CityNormalizer _normalizer;
        private readonly TimeSpan _cacheExpiration;

        public WeatherService(ICityResolver cityResolver, IWeatherProvider weatherProvider, IMemoryCache cache, CityNormalizer normalizer, IConfiguration configuration)
        {
            _cityResolver = cityResolver;
            _openMeteoProvider = weatherProvider;
            _cache = cache;
            _normalizer = normalizer;

            int minutes = configuration.GetValue<int>("CacheExpirationMinutes", 30);
            if (minutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minutes), "Cache expiration must be greater than zero.");
            }

            _cacheExpiration = TimeSpan.FromMinutes(minutes);
        }
        public async Task<ForecastDailyResult> GetWeatherByDateAsync(string city, DateOnly date)
        {
            string provider = _openMeteoProvider.Source;
            string cityNormalized = _normalizer.CityNormalize(city);

            string cacheKey = $"weather:{provider}:{cityNormalized}:{date.ToString("yyyy-MM-dd")}";

            bool cacheHit = _cache.TryGetValue(cacheKey, out ForecastDailyResult? forecastDailyCached);
            if (!cacheHit || forecastDailyCached == null)
            {
                var location = await _cityResolver.ResolveCityAsync(city);
                var weatherForecast = await _openMeteoProvider.GetByCoordsAsync(location.Coordinate, date); //здесь надо обработчик ошибок
                
                ForecastDailyResult forecastDailyResult = new ForecastDailyResult
                {
                    Location = location,
                    WeatherForecast = weatherForecast,
                    FetchedAt = DateTimeOffset.UtcNow,
                    iconUrl = "url-path",
                    Source = _openMeteoProvider.Source
                };

                _cache.Set(cacheKey, forecastDailyResult, _cacheExpiration);

                return forecastDailyResult;

            }
            
            return forecastDailyCached;
        }

        public async Task<ForecastWeekResult> Get7DaysWeatherAsync(string city)
        {
            string provider = _openMeteoProvider.Source;
            string cityNormalized = _normalizer.CityNormalize(city);
            DateOnly dateNow = DateOnly.FromDateTime(DateTime.UtcNow);

            string cacheKey = $"weather-week:{provider}:{cityNormalized}:{dateNow.ToString("yyyy-MM-dd")}";

            bool cacheHit = _cache.TryGetValue(cacheKey, out ForecastWeekResult? forecastWeekCached);

            if (!cacheHit || forecastWeekCached == null)
            {
                var location = await _cityResolver.ResolveCityAsync(city);
                var weatherForecast = await _openMeteoProvider.Get7DaysByCoordsAsync(location.Coordinate); //здесь надо обработчик ошибок

                ForecastWeekResult forecastWeekResult = new ForecastWeekResult
                {
                    Location = location,
                    days = weatherForecast,
                    FetchedAt = DateTimeOffset.UtcNow,
                    iconUrl = "url-path",
                    Source = _openMeteoProvider.Source
                };

                _cache.Set(cacheKey, forecastWeekResult, _cacheExpiration);

                return forecastWeekResult;
            }

            return forecastWeekCached;
        }
    }
}
