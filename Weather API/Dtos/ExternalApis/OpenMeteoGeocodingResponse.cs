namespace Weather_API.Dtos.ExternalApis
{
    public class OpenMeteoGeocodingResponse
    {
        public List<OpenMeteoLocation> Results { get; set; }
    }

    public class OpenMeteoLocation
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Name { get; set; }
    }
}
