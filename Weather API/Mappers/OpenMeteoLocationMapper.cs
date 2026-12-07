using Weather_API.Dtos.ExternalApis;
using Weather_API.Models;

namespace Weather_API.Mappers
{
    public class OpenMeteoLocationMapper
    {
        public Location Map(OpenMeteoLocation location)
        {

            var latitude = location.Latitude;
            var longitude = location.Longitude;
            var city = location.Name;

            return new Location(new Coordinates(latitude, longitude), city);
        }
    }
}
