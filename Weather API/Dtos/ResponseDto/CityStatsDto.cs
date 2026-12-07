namespace Weather_API.Dtos.ResponseDto
{
    public record CityStatsDto
    {
        public required string City { get; set; }
        public int Count { get; set; } 
    }
}
