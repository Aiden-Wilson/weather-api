using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Weather_API.DataAccess.Entities;
using Weather_API.DataAccess.Repository;
using Weather_API.Middlewares;
using Weather_API.Models;
using Weather_API.Models.Enums;

namespace Weather_API.Tests
{
    public class WeatherStatisticsMiddlewareTests
    {
        [Theory]
        [InlineData(StatusCodes.Status200OK, WeatherEndpointType.Day)]
        [InlineData(StatusCodes.Status304NotModified, WeatherEndpointType.Day)]
        [InlineData(StatusCodes.Status200OK, WeatherEndpointType.Week)]
        [InlineData(StatusCodes.Status304NotModified, WeatherEndpointType.Week)]
        public async Task InvokeAsync_WhenWeatherResponseIsSuccessful_SavesFinalStatus(
            int statusCode,
            WeatherEndpointType endpoint)
        {
            // Arrange
            var repositoryMock = new Mock<IRequestRepository>(MockBehavior.Strict);
            var statsContext = new WeatherRequestStatsContext();
            var stats = CreateStats(endpoint);
            var path = endpoint == WeatherEndpointType.Day
                ? "/api/weather/Moscow"
                : "/api/Weather/Moscow/week";
            var httpContext = CreateHttpContext(path);
            var nextCalls = 0;
            WeatherRequestStats? savedStats = null;
            int? statusAtSave = null;

            repositoryMock
                .Setup(r => r.SaveStatsAsync(It.IsAny<WeatherRequestStats>()))
                .Callback<WeatherRequestStats>(value =>
                {
                    savedStats = value;
                    statusAtSave = value.StatusCode;
                })
                .Returns(Task.CompletedTask);

            var middleware = new WeatherStatisticsMiddleware(
                repositoryMock.Object,
                statsContext,
                NullLogger<WeatherStatisticsMiddleware>.Instance);

            RequestDelegate next = context =>
            {
                nextCalls++;
                // Simulate the service preparing stats and MVC selecting a response.
                statsContext.Stats = stats;
                context.Response.StatusCode = statusCode;
                return Task.CompletedTask;
            };

            // Act
            await middleware.InvokeAsync(httpContext, next);

            // Assert
            Assert.Equal(1, nextCalls);
            Assert.Same(stats, savedStats);
            Assert.Equal(statusCode, statusAtSave);
            Assert.Equal(statusCode, httpContext.Response.StatusCode);
            repositoryMock.Verify(r => r.SaveStatsAsync(stats), Times.Once());
            repositoryMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(StatusCodes.Status200OK)]
        [InlineData(StatusCodes.Status304NotModified)]
        public async Task InvokeAsync_WhenStatsAreMissing_DoesNotSave(int statusCode)
        {
            // Arrange
            var repositoryMock = new Mock<IRequestRepository>(MockBehavior.Strict);
            var statsContext = new WeatherRequestStatsContext();
            var httpContext = CreateHttpContext("/api/weather/Moscow");
            var nextCalls = 0;
            var middleware = new WeatherStatisticsMiddleware(
                repositoryMock.Object,
                statsContext,
                NullLogger<WeatherStatisticsMiddleware>.Instance);

            // Act
            await middleware.InvokeAsync(httpContext, context =>
            {
                nextCalls++;
                context.Response.StatusCode = statusCode;
                return Task.CompletedTask;
            });

            // Assert
            Assert.Equal(1, nextCalls);
            Assert.Equal(statusCode, httpContext.Response.StatusCode);
            repositoryMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(StatusCodes.Status400BadRequest)]
        [InlineData(StatusCodes.Status404NotFound)]
        [InlineData(StatusCodes.Status429TooManyRequests)]
        [InlineData(StatusCodes.Status500InternalServerError)]
        [InlineData(StatusCodes.Status502BadGateway)]
        public async Task InvokeAsync_WhenWeatherResponseIsAnError_DoesNotSave(int statusCode)
        {
            // Arrange
            var repositoryMock = new Mock<IRequestRepository>(MockBehavior.Strict);
            var statsContext = new WeatherRequestStatsContext { Stats = CreateStats() };
            var httpContext = CreateHttpContext("/api/weather/Moscow");
            var middleware = new WeatherStatisticsMiddleware(
                repositoryMock.Object,
                statsContext,
                NullLogger<WeatherStatisticsMiddleware>.Instance);

            // Act
            await middleware.InvokeAsync(httpContext, context =>
            {
                context.Response.StatusCode = statusCode;
                return Task.CompletedTask;
            });

            // Assert
            Assert.Equal(statusCode, httpContext.Response.StatusCode);
            repositoryMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData("/health/live")]
        [InlineData("/api/stats/requests")]
        [InlineData("/static/icons/clear.png")]
        [InlineData("/api/weather-other")]
        public async Task InvokeAsync_WhenPathIsNotWeather_DoesNotSave(string path)
        {
            // Arrange
            var repositoryMock = new Mock<IRequestRepository>(MockBehavior.Strict);
            var statsContext = new WeatherRequestStatsContext { Stats = CreateStats() };
            var httpContext = CreateHttpContext(path);
            var nextCalls = 0;
            var middleware = new WeatherStatisticsMiddleware(
                repositoryMock.Object,
                statsContext,
                NullLogger<WeatherStatisticsMiddleware>.Instance);

            // Act
            await middleware.InvokeAsync(httpContext, context =>
            {
                nextCalls++;
                context.Response.StatusCode = StatusCodes.Status200OK;
                return Task.CompletedTask;
            });

            // Assert
            Assert.Equal(1, nextCalls);
            Assert.Equal(StatusCodes.Status200OK, httpContext.Response.StatusCode);
            repositoryMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(StatusCodes.Status200OK)]
        [InlineData(StatusCodes.Status304NotModified)]
        public async Task InvokeAsync_WhenRepositoryThrows_LogsErrorAndPreservesResponse(
            int statusCode)
        {
            // Arrange
            var repositoryMock = new Mock<IRequestRepository>(MockBehavior.Strict);
            var loggerMock = new Mock<ILogger<WeatherStatisticsMiddleware>>();
            var stats = CreateStats();
            var statsContext = new WeatherRequestStatsContext { Stats = stats };
            var httpContext = CreateHttpContext("/api/weather/Moscow");
            var expectedException = new InvalidOperationException("Database operation failed");

            repositoryMock
                .Setup(r => r.SaveStatsAsync(stats))
                .ThrowsAsync(expectedException);

            var middleware = new WeatherStatisticsMiddleware(
                repositoryMock.Object,
                statsContext,
                loggerMock.Object);

            // Act
            var exception = await Record.ExceptionAsync(() =>
                middleware.InvokeAsync(httpContext, context =>
                {
                    context.Response.StatusCode = statusCode;
                    return Task.CompletedTask;
                }));

            // Assert
            Assert.Null(exception);
            Assert.Equal(statusCode, httpContext.Response.StatusCode);
            repositoryMock.Verify(r => r.SaveStatsAsync(stats), Times.Once());
            repositoryMock.VerifyNoOtherCalls();
            loggerMock.Verify(
                logger => logger.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.Is<Exception?>(value => ReferenceEquals(value, expectedException)),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once());
        }

        [Fact]
        public async Task InvokeAsync_WhenNextThrows_PropagatesExceptionWithoutSaving()
        {
            // Arrange
            var repositoryMock = new Mock<IRequestRepository>(MockBehavior.Strict);
            var statsContext = new WeatherRequestStatsContext { Stats = CreateStats() };
            var httpContext = CreateHttpContext("/api/weather/Moscow");
            var expectedException = new InvalidOperationException("Controller failed");
            var middleware = new WeatherStatisticsMiddleware(
                repositoryMock.Object,
                statsContext,
                NullLogger<WeatherStatisticsMiddleware>.Instance);

            RequestDelegate next = _ => Task.FromException(expectedException);

            // Act
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                middleware.InvokeAsync(httpContext, next));

            // Assert
            Assert.Same(expectedException, exception);
            repositoryMock.VerifyNoOtherCalls();
        }

        private static WeatherRequestStats CreateStats(
            WeatherEndpointType endpoint = WeatherEndpointType.Day)
        {
            return new WeatherRequestStats
            {
                City = "moscow",
                TimestampUtc = new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc),
                Endpoint = endpoint,
                Date = endpoint == WeatherEndpointType.Day ? new DateOnly(2026, 11, 30) : null,
                CacheHit = true,
                LatencyMs = 12
            };
        }

        private static DefaultHttpContext CreateHttpContext(string path)
        {
            var context = new DefaultHttpContext();
            context.Request.Path = path;
            return context;
        }
    }
}
