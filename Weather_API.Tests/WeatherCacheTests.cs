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
    public class WeatherCacheTests
    {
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
        [Fact]
        public void AllowEnqueue_WhenRequestIsNotScheduled_ReturnsTrue()
        {
            var cityNormalizer = new CityNormalizer();

            var queue = new WeatherRefreshQueue(cityNormalizer);

            var request = new WeatherRefreshRequest 
            {
                City = "Moscow",
                Date = new DateOnly(2026, 12, 04),
                EndpointType = WeatherEndpointType.Day
            };

            var firstAdded = queue.TryEnqueue(request);

            Assert.True(firstAdded);
        }

        [Fact]
        public void AllowEnqueue_WhenRequestIsScheduled_ReturnsFalse()
        {
            var cityNormalizer = new CityNormalizer();

            var queue = new WeatherRefreshQueue(cityNormalizer);

            var request = new WeatherRefreshRequest
            {
                City = "Moscow",
                Date = new DateOnly(2026, 12, 04),
                EndpointType = WeatherEndpointType.Day
            };
            var firstAdded = queue.TryEnqueue(request);
            var secondAdded = queue.TryEnqueue(request);

            Assert.False(secondAdded);
        }
        [Fact]
        public async Task TryEnqueue_WhenPreviousRequestIsFinished_ReturnsTrue()
        {
            var cityNormalizer = new CityNormalizer();

            var queue = new WeatherRefreshQueue(cityNormalizer);

            var request = new WeatherRefreshRequest
            {
                City = "Moscow",
                Date = new DateOnly(2026, 12, 04),
                EndpointType = WeatherEndpointType.Day
            };

            var firstAdded = queue.TryEnqueue(request);
            Assert.True(firstAdded);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

            var dequeuedRequest = await queue.DequeueAsync(cts.Token);

            queue.MarkCompleted(dequeuedRequest);

            var secondAdded = queue.TryEnqueue(request);

            Assert.True(secondAdded);
            Assert.False(queue.TryEnqueue(request));
        }

        [Fact]
        public async Task GetWeatherByDateAsync_WhenCachedEntryIsFresh_DoesNotEnqueueRefresh()
        {
            var cityNormalizer = new CityNormalizer();
            var refreshQueue = new Mock<IWeatherRefreshQueue>();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var configuration = new ConfigurationBuilder().Build();

            var weatherCache = new WeatherCache(memoryCache, configuration);

            string city = "Moscow";
            DateOnly date = new DateOnly(2026, 11, 30);
            string provider = "open-meteo";

            var forecast = new ForecastDailyResult
            {
                FetchedAt = DateTimeOffset.UtcNow,
                Location = new Location(new Coordinates(1, 1), city),
                Source = "Open-Meteo",
                WeatherForecast = new WeatherForecast(
                    date.ToDateTime(TimeOnly.MinValue),
                    -5,
                    WeatherCondition.Clear)
            };

            weatherCache.SetDaily(
                provider,
                cityNormalizer.Normalize(city), 
                date,
                forecast);

            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            providerMock
                .Setup(p => p.Source)
                .Returns(provider);

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue.Object,
                statsContext);

            var weatherForecast = await weatherService.GetWeatherByDateAsync(city, date);

            Assert.Same(forecast, weatherForecast);

            refreshQueue.Verify(
                q => q.TryEnqueue(It.IsAny<WeatherRefreshRequest>()),
                Times.Never());
        }

        [Fact]
        public async Task GetWeatherByDateAsync_WhenCachedEntryIsNotFresh_DoEnqueueRefresh()
        {
            var cityNormalizer = new CityNormalizer();
            var refreshQueue = new Mock<IWeatherRefreshQueue>();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var configuration = new ConfigurationBuilder().Build();

            var weatherCache = new WeatherCache(memoryCache, configuration);

            string city = "Moscow";
            DateOnly date = new DateOnly(2026, 11, 30);
            string provider = "open-meteo";

            var forecast = new ForecastDailyResult
            {
                FetchedAt = DateTimeOffset.UtcNow.AddMinutes(-25),
                Location = new Location(new Coordinates(1, 1), city),
                Source = "Open-Meteo",
                WeatherForecast = new WeatherForecast(
                    date.ToDateTime(TimeOnly.MinValue),
                    -5,
                    WeatherCondition.Clear)
            };

            weatherCache.SetDaily(
                provider,
                cityNormalizer.Normalize(city),
                date,
                forecast);

            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            providerMock
                .Setup(p => p.Source)
                .Returns(provider);

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue.Object,
                statsContext);

            var weatherForecast = await weatherService.GetWeatherByDateAsync(city, date);

            Assert.Same(forecast, weatherForecast);

            refreshQueue.Verify(
                q => q.TryEnqueue(It.Is<WeatherRefreshRequest>(r =>
                    r.City == city &&
                    r.Date == date &&
                    r.EndpointType == WeatherEndpointType.Day)),
                Times.Once());
        }

        [Fact]
        public async Task Get7DaysWeatherAsync_WhenCachedEntryIsFresh_DoesNotEnqueueRefresh()
        {
            var cityNormalizer = new CityNormalizer();
            var refreshQueue = new Mock<IWeatherRefreshQueue>();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var configuration = new ConfigurationBuilder().Build();

            var weatherCache = new WeatherCache(memoryCache, configuration);

            string city = "Moscow";
            DateOnly date = DateOnly.FromDateTime(DateTime.UtcNow);
            string provider = "open-meteo";

            var forecast = new ForecastWeekResult
            {
                FetchedAt = DateTimeOffset.UtcNow,
                Location = new Location(new Coordinates(1, 1), city),
                Source = "Open-Meteo",
                days = [new WeatherForecast(
                    date.ToDateTime(TimeOnly.MinValue),
                    -5,
                    WeatherCondition.Clear)]
            };

            weatherCache.SetWeek(
                provider,
                cityNormalizer.Normalize(city),
                date,
                forecast);

            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            providerMock
                .Setup(p => p.Source)
                .Returns(provider);

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue.Object,
                statsContext);

            var weatherForecast = await weatherService.Get7DaysWeatherAsync(city);

            Assert.Same(forecast, weatherForecast);

            refreshQueue.Verify(
                q => q.TryEnqueue(It.IsAny<WeatherRefreshRequest>()),
                Times.Never());
        }

        [Fact]
        public async Task Get7DaysWeatherAsync_WhenCachedEntryIsNotFresh_DoEnqueueRefresh()
        {
            var cityNormalizer = new CityNormalizer();
            var refreshQueue = new Mock<IWeatherRefreshQueue>();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());
            var configuration = new ConfigurationBuilder().Build();

            var weatherCache = new WeatherCache(memoryCache, configuration);

            string city = "Moscow";
            DateOnly date = DateOnly.FromDateTime(DateTime.UtcNow);
            string provider = "open-meteo";

            var forecast = new ForecastWeekResult
            {
                FetchedAt = DateTimeOffset.UtcNow.AddMinutes(-25),
                Location = new Location(new Coordinates(1, 1), city),
                Source = "Open-Meteo",
                days = [new WeatherForecast(
                    date.ToDateTime(TimeOnly.MinValue),
                    -5,
                    WeatherCondition.Clear)]
            };

            weatherCache.SetWeek(
                provider,
                cityNormalizer.Normalize(city),
                date,
                forecast);

            var providerMock = new Mock<IWeatherProvider>();
            var resolverMock = new Mock<ICityResolver>();

            providerMock
                .Setup(p => p.Source)
                .Returns(provider);

            var logger = NullLogger<WeatherService>.Instance;
            var loggerCache = NullLogger<WeatherCacheUpdater>.Instance;

            var cacheUpdater = new WeatherCacheUpdater(resolverMock.Object, providerMock.Object, cityNormalizer, loggerCache, weatherCache);

            var statsContext = new WeatherRequestStatsContext();

            var weatherService = new WeatherService(
                providerMock.Object,
                cityNormalizer,
                logger,
                weatherCache,
                cacheUpdater,
                refreshQueue.Object,
                statsContext);

            var weatherForecast = await weatherService.Get7DaysWeatherAsync(city);

            Assert.Same(forecast, weatherForecast);

            refreshQueue.Verify(
            q => q.TryEnqueue(It.Is<WeatherRefreshRequest>(r =>
                r.City == city &&
                r.Date == date &&
                r.EndpointType == WeatherEndpointType.Week)),
            Times.Once());
        }
    }
}
