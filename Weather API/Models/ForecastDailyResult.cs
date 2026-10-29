namespace Weather_API.Models
{
    public record ForecastDailyResult
    {
        public Location Location { get; init; }
        public WeatherForecast WeatherForecast { get; init; }
        public string Source { get; init; }
        public required DateTimeOffset FetchedAt { get; init; }
        public string iconUrl { get; init; }
    }

}
