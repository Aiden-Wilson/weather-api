using Weather_API.Dtos.ExternalApis;
using Weather_API.Models;

namespace Weather_API.Mappers
{
    public class OpenMeteoWeatherMapper
    {
        public WeatherForecast Map(OpenMeteoWeatherResponse response)
        {
            var daily = response.Daily;

            var date = daily.Time.First();
            var temperature = daily.TemperatureMean.First();
            var weatherCode = daily.WeatherCode.First();

            var condition = MapCondition(weatherCode);

            return new WeatherForecast(date, temperature, condition);

            
        }
        public List<WeatherForecast> MapRange(OpenMeteoWeatherResponse response)
        {
            var daily = response.Daily;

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

        

        private static string MapCondition(int code) => code switch
        {
            0 => "clear",
            1 or 2 or 3 => "cloudy",
            45 or 48 => "fog",
            51 or 53 or 55 or 56 or 57 => "drizzle",
            61 or 63 or 65 or 66 or 67 => "rain",
            71 or 73 or 75 or 77 => "snow",
            80 or 81 or 82 or 85 or 86 => "shower",
            95 or 96 or 97 or 99 => "storm",
            _ => "Unknown"
        };
    }
}
