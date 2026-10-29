using System.Text.Json.Serialization;

namespace Weather_API.Dtos.ExternalApis
{
    public class OpenMeteoWeatherResponse
    {
        public double Latitude { get; init; }

        public double Longitude { get; init; }

        public OpenMeteoDaily Daily { get; init; }
    }

    public class OpenMeteoDaily
    {
        public List<DateTime> Time { get; init; }

        [JsonPropertyName("temperature_2m_mean")]
        public List<double> TemperatureMean { get; init; }

        [JsonPropertyName("weather_code")]
        public List<int> WeatherCode { get; init; }
    }
}
