using Weather_API.Dtos.ExternalApis;
using Weather_API.Dtos.ResponseDto;
using Weather_API.Models;

namespace Weather_API.Mappers
{
    public class WeatherByWeekResponseMapper
    {
        public WeatherWeekResponseDto Map(ForecastWeekResult forecast, string baseUrl)
        {
            var city = forecast.Location.City;
            var days = forecast.days;
            var source = forecast.Source;
            var fetchedAt = forecast.FetchedAt;

            return new WeatherWeekResponseDto
            {
                City = city,
                Days = days.Select(day => new Day
                {
                    Condition = day.Condition.ToString().ToLowerInvariant(),
                    Date = DateOnly.FromDateTime(day.Date),
                    TemperatureC = day.TemperatureC,
                    IconUrl = $"{baseUrl}/static/icons/{day.Condition.ToString().ToLowerInvariant()}.png"
                }).ToList(),
                Source = source,
                FetchedAt = fetchedAt
            };
        }
    }
}
