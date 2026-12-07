using Weather_API.Models.Enums;

namespace Weather_API.Cache
{
    public class WeatherRefreshRequest
    {
        public required string City { get; init; }
        public DateOnly Date { get; init; }
        public WeatherEndpointType EndpointType { get; init; }
    }
}
