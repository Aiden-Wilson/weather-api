using System.Text.Json.Serialization;

namespace Weather_API.Dtos.ExternalApis
{
    public record OpenMeteoWeatherResponse
    {
        public double Latitude { get; init; }

        public double Longitude { get; init; }

        public OpenMeteoDaily? Daily { get; init; }
    }

    public record OpenMeteoDaily
    {
        public required List<DateTime> Time { get; init; }

        [JsonPropertyName("temperature_2m_mean")]
        public required List<double> TemperatureMean { get; init; }

        [JsonPropertyName("weather_code")]
        public required List<int> WeatherCode { get; init; }
    }
}
