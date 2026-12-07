using System.ComponentModel.DataAnnotations;
using Weather_API.Models.Enums;

namespace Weather_API.DataAccess.Entities
{
    public class WeatherRequestStats
    {
        [Key]
        public long Id { get; set; }
        public DateTime TimestampUtc { get; set; }
        public WeatherEndpointType Endpoint { get; set; }
        [MaxLength(100)]
        public required string City { get; set; }
        public DateOnly? Date { get; set; }
        public bool CacheHit { get; set; }
        public int StatusCode { get; set; }
        public int LatencyMs { get; set; }
    }
}
