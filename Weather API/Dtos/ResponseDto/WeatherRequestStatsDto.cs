using Weather_API.Models.Enums;

namespace Weather_API.Dtos.ResponseDto
{
    public record WeatherRequestStatsDto
    {
        public long Id { get; set; }
        public DateTime TimestampUtc { get; set; }
        public required string Endpoint { get; set; }
        public required string City { get; set; }
        public DateOnly? Date { get; set; }
        public bool CacheHit { get; set; }
        public int StatusCode { get; set; }
        public int LatencyMs { get; set; }
    }
}
