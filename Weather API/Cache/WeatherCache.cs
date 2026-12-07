using Microsoft.Extensions.Caching.Memory;
using Weather_API.Models;

namespace Weather_API.Cache
{
    public class WeatherCache
    {
        private readonly TimeSpan _cacheExpiration;
        private readonly IMemoryCache _cache;

        public WeatherCache(IMemoryCache cache, IConfiguration configuration)
        {
            _cache = cache;

            int minutes = configuration.GetValue<int>("CacheExpirationMinutes", 30);
            if (minutes <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minutes), "Cache expiration must be greater than zero.");
            }

            _cacheExpiration = TimeSpan.FromMinutes(minutes);
        }

        private string CreateCacheKeyDaily(
            string provider,
            string cityNormalized,
            DateOnly date)
        {
            return $"weather:day:{provider}:{cityNormalized}:{date.ToString("yyyy-MM-dd")}";
        }

        private string CreateCacheKeyWeek(
            string provider,
            string cityNormalized,
            DateOnly date)
        {
            return $"weather:week:{provider}:{cityNormalized}:{date.ToString("yyyy-MM-dd")}";
        }

        public bool TryGetDaily(
            string provider,
            string cityNormalized,
            DateOnly date,
            out ForecastDailyResult? forecast)
        {
            var cacheKey = CreateCacheKeyDaily(provider, cityNormalized, date);
            bool cacheHit = _cache.TryGetValue(cacheKey, out ForecastDailyResult? forecastDailyCached);
            forecast = forecastDailyCached;
            return cacheHit;
        }

        public void SetDaily(
            string provider,
            string cityNormalized,
            DateOnly date,
            ForecastDailyResult forecastDailyResult)
        {
            var cacheKey = CreateCacheKeyDaily(provider, cityNormalized, date);
            _cache.Set(cacheKey, forecastDailyResult, _cacheExpiration);
        }

        public bool TryGet7Days(
            string provider,
            string cityNormalized,
            DateOnly date,
            out ForecastWeekResult? forecast)
        {
            var cacheKey = CreateCacheKeyWeek(provider, cityNormalized, date);
            bool cacheHit = _cache.TryGetValue(cacheKey, out ForecastWeekResult? forecastWeekCached);
            forecast = forecastWeekCached;
            return cacheHit;
        }

        public void SetWeek(
            string provider,
            string cityNormalized,
            DateOnly date,
            ForecastWeekResult forecastWeekResult)
        {
            var cacheKey = CreateCacheKeyWeek(provider, cityNormalized, date);
            _cache.Set(cacheKey, forecastWeekResult, _cacheExpiration);
        }

        public bool ShouldRefresh(DateTimeOffset fetchedAt)
        {
            var age = DateTimeOffset.UtcNow - fetchedAt;
            return age >= _cacheExpiration * 0.8;
        }
    }
}
