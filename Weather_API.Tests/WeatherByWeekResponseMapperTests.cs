using Weather_API.Mappers;
using Weather_API.Models;
using Weather_API.Models.Enums;

namespace Weather_API.Tests
{
    
    public class WeatherByWeekResponseMapperTests
    {
        [Theory]
        [InlineData(WeatherCondition.Cloudy,
            "https://weather.example/static/icons/cloudy.png")]

        [InlineData(WeatherCondition.Fog,
            "https://weather.example/static/icons/fog.png")]

        [InlineData(WeatherCondition.Drizzle,
            "https://weather.example/static/icons/drizzle.png")]

        [InlineData(WeatherCondition.Rain,
            "https://weather.example/static/icons/rain.png")]

        [InlineData(WeatherCondition.Snow,
            "https://weather.example/static/icons/snow.png")]

        [InlineData(WeatherCondition.Shower,
            "https://weather.example/static/icons/shower.png")]

        [InlineData(WeatherCondition.Storm,
            "https://weather.example/static/icons/storm.png")]

        [InlineData(WeatherCondition.Unknown,
            "https://weather.example/static/icons/unknown.png")]
        public void Map_WhenGivenCondition_ReturnsExpectedIconUrl(WeatherCondition condition, string expectedIconUrl)
        {
            WeatherByWeekResponseMapper mapper = new WeatherByWeekResponseMapper();
            ForecastWeekResult weeklyResult = new ForecastWeekResult
            {
                FetchedAt = DateTimeOffset.Now,
                Location = new Location(new Coordinates(1,1), "Moscow"),
                Source = "null",
                days = new List<WeatherForecast>()
                { 
                    new WeatherForecast(DateTime.UtcNow, 22.0, condition)
                }
                

            };
            var baseUrl = "https://weather.example";
            var response = mapper.Map(weeklyResult, baseUrl);
            Assert.Equal(expectedIconUrl, response.Days.First().IconUrl);
        }
    }
}
