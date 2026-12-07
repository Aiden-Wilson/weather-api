namespace Weather_API.Models
{
    public record ForecastWeekResult
    {
        public required Location Location { get; init; }
        public required List<WeatherForecast> days { get; init; }
        public required string Source { get; init; }
        public required DateTimeOffset FetchedAt { get; init; }
    }

}
