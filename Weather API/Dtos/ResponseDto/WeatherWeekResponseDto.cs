namespace Weather_API.Dtos.ResponseDto
{
    public record WeatherWeekResponseDto
    {
        public required string City { get; set; }

        public required List<Day> Days { get; set; }
        public required string Source { get; set; }
        public DateTimeOffset FetchedAt { get; set; }
    }

    public record Day
    {
        public DateOnly Date { get; set; }
        public required string Condition{ get; set; }
        public double TemperatureC { get; set; }
        public required string IconUrl { get; set; }
    }
}
