namespace Weather_API.Dtos.ResponseDto
{
    public class WeatherByDateResponseDto
    {
        public string City { get; set; }
        public DateTime Date { get; set; }
        public string Condition { get; set; }
        public double TemperatureC { get; set; }
        public string IconUrl { get; set; }
        public string Source { get; set; }
        public DateTimeOffset FetchedAt { get; set; }
    }
}
