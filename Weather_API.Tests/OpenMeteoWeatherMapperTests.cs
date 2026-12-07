using Weather_API.Dtos.ExternalApis;
using Weather_API.Mappers;
using Weather_API.Models.Enums;

namespace Weather_API.Tests
{
    public class OpenMeteoWeatherMapperTests
    {
        [Theory]
        [InlineData(0, WeatherCondition.Clear)]

        [InlineData(1, WeatherCondition.Cloudy)]
        [InlineData(2, WeatherCondition.Cloudy)]
        [InlineData(3, WeatherCondition.Cloudy)]

        [InlineData(45, WeatherCondition.Fog)]
        [InlineData(48, WeatherCondition.Fog)]

        [InlineData(51, WeatherCondition.Drizzle)]
        [InlineData(53, WeatherCondition.Drizzle)]
        [InlineData(55, WeatherCondition.Drizzle)]
        [InlineData(56, WeatherCondition.Drizzle)]
        [InlineData(57, WeatherCondition.Drizzle)]

        [InlineData(61, WeatherCondition.Rain)]
        [InlineData(63, WeatherCondition.Rain)]
        [InlineData(65, WeatherCondition.Rain)]
        [InlineData(66, WeatherCondition.Rain)]
        [InlineData(67, WeatherCondition.Rain)]

        [InlineData(71, WeatherCondition.Snow)]
        [InlineData(73, WeatherCondition.Snow)]
        [InlineData(75, WeatherCondition.Snow)]
        [InlineData(77, WeatherCondition.Snow)]
        [InlineData(85, WeatherCondition.Snow)]
        [InlineData(86, WeatherCondition.Snow)]

        [InlineData(80, WeatherCondition.Shower)]
        [InlineData(81, WeatherCondition.Shower)]
        [InlineData(82, WeatherCondition.Shower)]

        [InlineData(95, WeatherCondition.Storm)]
        [InlineData(96, WeatherCondition.Storm)]
        [InlineData(99, WeatherCondition.Storm)]

        [InlineData(999, WeatherCondition.Unknown)]
        public void Map_WhenWeatherCodeIsZero_ExpectedCondition(
            int code,
            WeatherCondition expectedCondition)
        {
            //Arrange
            OpenMeteoWeatherMapper mapper = new OpenMeteoWeatherMapper();
            OpenMeteoDaily daily = new OpenMeteoDaily
            {
                TemperatureMean = [20.0],
                Time = [new DateTime(2026, 11, 27, 16, 0, 0)],
                WeatherCode = [code]
            };

            //Act
            var forecast = mapper.Map(daily);

            //Assert
            Assert.Equal(expectedCondition, forecast.Condition);
        }
    }
}
