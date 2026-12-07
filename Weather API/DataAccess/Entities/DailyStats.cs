using System.ComponentModel.DataAnnotations;

namespace Weather_API.DataAccess.Entities
{
    public class DailyStats
    {
        public DateOnly Date { get; set; }
        [MaxLength(100)]
        public required string City { get; set; }
        public int Count { get; set; }
    }
}
