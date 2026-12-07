using Weather_API.Dtos.ExternalApis;
using Weather_API.Models;
using Weather_API.Models.Enums;

namespace Weather_API.Mappers
{
    public class OpenMeteoWeatherMapper
    {
        public WeatherForecast Map(OpenMeteoDaily daily)
        {
            var date = daily.Time.First();
            var temperature = daily.TemperatureMean.First();
            var weatherCode = daily.WeatherCode.First();

            var condition = MapCondition(weatherCode);

            return new WeatherForecast(date, temperature, condition);

            
        }
        public List<WeatherForecast> MapRange(OpenMeteoDaily daily)
        {
            
            var dates = daily.Time;
            var temperatures = daily.TemperatureMean;
            var weatherCodes = daily.WeatherCode;

            var weatherForecast = dates.Select((date, index) => new WeatherForecast(
                date,
                temperatures[index],
                MapCondition(weatherCodes[index])
            ))
            .ToList();

            return weatherForecast;
        }

        

        private static WeatherCondition MapCondition(int code) => code switch
        {
            0 => WeatherCondition.Clear,
            1 or 2 or 3 => WeatherCondition.Cloudy,
            45 or 48 => WeatherCondition.Fog,
            51 or 53 or 55 or 56 or 57 => WeatherCondition.Drizzle,
            61 or 63 or 65 or 66 or 67 => WeatherCondition.Rain,
            71 or 73 or 75 or 77 or 85 or 86 => WeatherCondition.Snow,
            80 or 81 or 82 => WeatherCondition.Shower,
            95 or 96 or 97 or 99 => WeatherCondition.Storm,
            _ => WeatherCondition.Unknown
        };
    }
}
