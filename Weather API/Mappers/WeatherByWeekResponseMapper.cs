using Weather_API.Dtos.ExternalApis;
using Weather_API.Dtos.ResponseDto;
using Weather_API.Models;

namespace Weather_API.Mappers
{
    public class WeatherByWeekResponseMapper
    {
        public WeatherWeekResponseDto Map(ForecastWeekResult forecast)
        {
            var city = forecast.Location.City;
            var days = forecast.days;
            var iconUrl = forecast.iconUrl;
            var source = forecast.Source;
            var fetchedAt = forecast.FetchedAt;

            return new WeatherWeekResponseDto
            {
                City = city,
                Days = days.Select(day => new Day
                {
                    Condition = day.Condition,
                    Date = day.Date,
                    TemperatureC = day.TemperatureC
                }).ToList(),
                IconUrl = iconUrl,
                Source = source,
                FetchedAt = fetchedAt
            };


        }
    }
}
