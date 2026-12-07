namespace Weather_API.Dtos.ResponseDto
{
    public record WeatherByDateResponseDto
    {
        public required string City { get; set; }
        public DateOnly Date { get; set; }
        public required string Condition { get; set; }
        public double TemperatureC { get; set; }
        public required string IconUrl { get; set; }
        public required string Source { get; set; }
        public DateTimeOffset FetchedAt { get; set; }
    }
}
