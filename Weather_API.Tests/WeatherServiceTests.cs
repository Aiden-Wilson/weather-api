using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Weather_API.Cache;
using Weather_API.Models;
using Weather_API.Models.Enums;
using Weather_API.Nomalizers;
using Weather_API.Providers;
using Weather_API.Resolvers;
using Weather_API.Services;

namespace Weather_API.Tests
{
    public class WeatherServiceTests
    {
        [Fact]
        public async Task GetWeatherByDateAsync_WhenCacheIsEmpty_CallsProviderOnce()
        {
            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            var cityNormalizer = new CityNormalizer();
            var configuration = new ConfigurationBuilder().Build();

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            string city = "Moscow";
            DateOnly date = new DateOnly(2026, 11, 30);

            Location location = new Location(new Coordinates(1, 1), city);
            resolverMock
                .Setup(r => r.ResolveCityAsync(city))
                .ReturnsAsync(location);

            providerMock
                .Setup(p => p.Source)
                .Returns("open-meteo");

            var expectedForecast = new WeatherForecast(
                date.ToDateTime(TimeOnly.MinValue),
                25.0,
                WeatherCondition.Clear);

            providerMock
                .Setup(p => p.GetByCoordsAsync(location.Coordinate, date))
                .ReturnsAsync(expectedForecast);

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var weatherCache = new WeatherCache(cache, configuration);
            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);
            var refreshQueue = new WeatherRefreshQueue(cityNormalizer);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue,
                statsContext);

            var weatherForecast = await weatherService.GetWeatherByDateAsync(city, date);

            Assert.Equal(expectedForecast, weatherForecast.WeatherForecast);

            Assert.NotNull(statsContext.Stats);
            Assert.False(statsContext.Stats.CacheHit);
            Assert.Equal(cityNormalizer.Normalize(city), statsContext.Stats.City);
            Assert.Equal(date, statsContext.Stats.Date);
            Assert.Equal(WeatherEndpointType.Day, statsContext.Stats.Endpoint);

            weatherForecast = await weatherService.GetWeatherByDateAsync(city, date);
            Assert.NotNull(statsContext.Stats);
            Assert.True(statsContext.Stats.CacheHit);

            providerMock.Verify(
                p => p.GetByCoordsAsync(location.Coordinate, date),
                Times.Once());
        }

        [Fact]
        public async Task GetWeatherByDateAsync_WhenDateChanges_CallsProviderFor()
        {
            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            var cityNormalizer = new CityNormalizer();
            var configuration = new ConfigurationBuilder().Build();

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            string city = "Moscow";
            DateOnly date_1 = new DateOnly(2026, 11, 30);
            DateOnly date_2 = new DateOnly(2026, 12, 30);

            Location location = new Location(new Coordinates(1, 1), city);
            resolverMock
                .Setup(r => r.ResolveCityAsync(city))
                .ReturnsAsync(location);

            providerMock
                .Setup(p => p.Source)
                .Returns("open-meteo");

            var expectedForecastForDate_1 = new WeatherForecast(
                date_1.ToDateTime(TimeOnly.MinValue),
                25.0,
                WeatherCondition.Clear);

            var expectedForecastForDate_2 = new WeatherForecast(
                date_2.ToDateTime(TimeOnly.MinValue),
                25.0,
                WeatherCondition.Clear);

            providerMock
                .Setup(p => p.GetByCoordsAsync(location.Coordinate, date_1))
                .ReturnsAsync(expectedForecastForDate_1);

            providerMock
                .Setup(p => p.GetByCoordsAsync(location.Coordinate, date_2))
                .ReturnsAsync(expectedForecastForDate_2);

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var weatherCache = new WeatherCache(cache, configuration);
            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);
            var refreshQueue = new WeatherRefreshQueue(cityNormalizer);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue,
                statsContext);

            var weatherForecast = await weatherService.GetWeatherByDateAsync(city, date_1);
            Assert.Equal(expectedForecastForDate_1, weatherForecast.WeatherForecast);
            Assert.NotNull(statsContext.Stats);
            Assert.False(statsContext.Stats.CacheHit);
            Assert.Equal(date_1, statsContext.Stats.Date);

            weatherForecast = await weatherService.GetWeatherByDateAsync(city, date_2);
            Assert.Equal(expectedForecastForDate_2, weatherForecast.WeatherForecast);
            Assert.NotNull(statsContext.Stats);
            Assert.False(statsContext.Stats.CacheHit);
            Assert.Equal(date_2, statsContext.Stats.Date);

            providerMock.Verify(
                p => p.GetByCoordsAsync(location.Coordinate, date_1),
                Times.Once());

            providerMock.Verify(
                p => p.GetByCoordsAsync(location.Coordinate, date_2),
                Times.Once());
        }

        [Fact]
        public async Task Get7DaysWeatherAsync_WhenCacheIsEmpty_CallsProviderOnce()
        {
            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            var cityNormalizer = new CityNormalizer();
            var configuration = new ConfigurationBuilder().Build();

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            string city = "Moscow";

            Location location = new Location(new Coordinates(1, 1), city);
            resolverMock
                .Setup(r => r.ResolveCityAsync(city))
                .ReturnsAsync(location);

            providerMock
                .Setup(p => p.Source)
                .Returns("open-meteo");


            var forecast = new WeatherForecast(
                new DateTime(2026, 11, 30),
                25.0,
                WeatherCondition.Clear);

            var expectedForecastList = new List<WeatherForecast>();
            expectedForecastList.Add(forecast);

            providerMock
                .Setup(p => p.Get7DaysByCoordsAsync(location.Coordinate))
                .ReturnsAsync(expectedForecastList);

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var weatherCache = new WeatherCache(cache, configuration);
            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);
            var refreshQueue = new WeatherRefreshQueue(cityNormalizer);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue,
                statsContext);

            var weatherWeekForecast = await weatherService.Get7DaysWeatherAsync(city);

            Assert.Equal(expectedForecastList, weatherWeekForecast.days);
            Assert.NotNull(statsContext.Stats);
            Assert.False(statsContext.Stats.CacheHit);
            Assert.Null(statsContext.Stats.Date);
            Assert.Equal(WeatherEndpointType.Week, statsContext.Stats.Endpoint);

            weatherWeekForecast = await weatherService.Get7DaysWeatherAsync(city);

            Assert.Equal(expectedForecastList, weatherWeekForecast.days);

            Assert.NotNull(statsContext.Stats);
            Assert.True(statsContext.Stats.CacheHit);
            Assert.Null(statsContext.Stats.Date);

            providerMock.Verify(
                p => p.Get7DaysByCoordsAsync(location.Coordinate),
                Times.Once());
        }

        [Fact]
        public async Task Get7DaysWeatherAsync_WhenCityChanges_CallsProviderForEachCity()
        {
            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            var cityNormalizer = new CityNormalizer();
            var configuration = new ConfigurationBuilder().Build();

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            string city_1 = "Moscow";
            string city_2 = "Kemerovo";

            Location location_1 = new Location(new Coordinates(1, 1), city_1);
            Location location_2 = new Location(new Coordinates(2, 2), city_2);
            resolverMock
                .Setup(r => r.ResolveCityAsync(city_1))
                .ReturnsAsync(location_1);

            resolverMock
                .Setup(r => r.ResolveCityAsync(city_2))
                .ReturnsAsync(location_2);

            providerMock
                .Setup(p => p.Source)
                .Returns("open-meteo");


            var forecast_1 = new WeatherForecast(
                new DateTime(2026, 11, 30),
                25.0,
                WeatherCondition.Clear);

            var expectedForecastList_1 = new List<WeatherForecast>();
            expectedForecastList_1.Add(forecast_1);

            var forecast_2 = new WeatherForecast(
                new DateTime(2026, 12, 30),
                26.0,
                WeatherCondition.Clear);

            var expectedForecastList_2 = new List<WeatherForecast>();
            expectedForecastList_2.Add(forecast_2);

            providerMock
                .Setup(p => p.Get7DaysByCoordsAsync(location_1.Coordinate))
                .ReturnsAsync(expectedForecastList_1);

            providerMock
                .Setup(p => p.Get7DaysByCoordsAsync(location_2.Coordinate))
                .ReturnsAsync(expectedForecastList_2);

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var weatherCache = new WeatherCache(cache, configuration);
            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);
            var refreshQueue = new WeatherRefreshQueue(cityNormalizer);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue,
                statsContext);

            var weatherWeekForecast = await weatherService.Get7DaysWeatherAsync(city_1);
            Assert.Equal(expectedForecastList_1, weatherWeekForecast.days);
            Assert.NotNull(statsContext.Stats);
            Assert.False(statsContext.Stats.CacheHit);
            Assert.Null(statsContext.Stats.Date);
            Assert.Equal(cityNormalizer.Normalize(city_1), statsContext.Stats.City);

            weatherWeekForecast = await weatherService.Get7DaysWeatherAsync(city_2);
            Assert.Equal(expectedForecastList_2, weatherWeekForecast.days);
            Assert.NotNull(statsContext.Stats);
            Assert.False(statsContext.Stats.CacheHit);
            Assert.Null(statsContext.Stats.Date);
            Assert.Equal(cityNormalizer.Normalize(city_2), statsContext.Stats.City);


            providerMock.Verify(
                p => p.Get7DaysByCoordsAsync(location_1.Coordinate),
                Times.Once());
            providerMock.Verify(
                p => p.Get7DaysByCoordsAsync(location_2.Coordinate),
                Times.Once());

        }
        [Fact]
        public async Task ShouldRefresh_WhenEntryIsFresh_ReturnsFalse()
        {
            var configuration = new ConfigurationBuilder().Build();

            using var cache = new MemoryCache(new MemoryCacheOptions());

            var weatherCache = new WeatherCache(cache, configuration);

            var fetchedAt = DateTimeOffset.UtcNow.AddMinutes(-5);

            var shouldRefresh = weatherCache.ShouldRefresh(fetchedAt);

            Assert.False(shouldRefresh);
        }

        [Fact]
        public async Task ShouldRefresh_WhenEntryIsNotFresh_ReturnsTrue()
        {
            var configuration = new ConfigurationBuilder().Build();

            using var cache = new MemoryCache(new MemoryCacheOptions());

            var weatherCache = new WeatherCache(cache, configuration);

            var fetchedAt = DateTimeOffset.UtcNow.AddMinutes(-27);

            var shouldRefresh = weatherCache.ShouldRefresh(fetchedAt);

            Assert.True(shouldRefresh);
        }
    }
}
