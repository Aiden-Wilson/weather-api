namespace Weather_API.Models
{
    public record ForecastDailyResult
    {
        public required Location Location { get; init; }
        public required WeatherForecast WeatherForecast { get; init; }
        public required string Source { get; init; }
        public  required DateTimeOffset FetchedAt { get; init; }
    }

}
