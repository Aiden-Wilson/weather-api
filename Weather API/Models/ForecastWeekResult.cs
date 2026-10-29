namespace Weather_API.Models
{
    public record ForecastWeekResult
    {
        public Location Location { get; init; }
        public List<WeatherForecast> days { get; init; }
        public string Source { get; init; }
        public required DateTimeOffset FetchedAt { get; init; }
        public string iconUrl { get; init; }
    }

}
