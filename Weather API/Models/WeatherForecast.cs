using Weather_API.Models.Enums;

namespace Weather_API.Models
{
    public record WeatherForecast(DateTime Date, double TemperatureC, WeatherCondition Condition);
}
