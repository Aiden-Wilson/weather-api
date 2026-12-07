using Weather_API.Dtos.ExternalApis;
using Weather_API.Dtos.ResponseDto;
using Weather_API.Models;

namespace Weather_API.Mappers
{
    public class WeatherByDateResponseMapper
    {
        public WeatherByDateResponseDto Map(ForecastDailyResult forecast, string baseUrl)
        {
            var city = forecast.Location.City;
            var date = DateOnly.FromDateTime(forecast.WeatherForecast.Date);
            var condition = forecast.WeatherForecast.Condition.ToString().ToLowerInvariant();
            var temperatureC = forecast.WeatherForecast.TemperatureC;
            var iconUrl = $"{baseUrl}/static/icons/{condition}.png";
            var source = forecast.Source;
            var fetchedAt = forecast.FetchedAt;

            return new WeatherByDateResponseDto
            {
                City = city,
                Date = date,
                Condition = condition,
                TemperatureC = temperatureC,
                IconUrl = iconUrl,
                Source = source,
                FetchedAt = fetchedAt
            };


        }
    }
}
