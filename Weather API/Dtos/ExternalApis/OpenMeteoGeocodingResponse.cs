namespace Weather_API.Dtos.ExternalApis
{
    public record OpenMeteoGeocodingResponse
    {
        public List<OpenMeteoLocation>? Results { get; init; }
    }

    public record OpenMeteoLocation
    {
        public double Latitude { get; init; }
        public double Longitude { get; init; }
        public required string Name { get; init; }
    }
}
