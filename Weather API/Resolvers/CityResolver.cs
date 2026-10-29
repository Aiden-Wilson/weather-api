using Weather_API.Models;
using Weather_API.Dtos.ExternalApis;
using Weather_API.Mappers;
using Weather_API.Exceptions;
using System.Text.Json;


namespace Weather_API.Resolvers
{
    public class CityResolver : ICityResolver
    {
        private readonly OpenMeteoLocationMapper _mapper;
        private readonly HttpClient _http;

        public CityResolver(HttpClient http, OpenMeteoLocationMapper mapper)
        {
            _http = http;
            _mapper = mapper;
            
        }

        public async Task<Location> ResolveCityAsync(string city)
        {
            OpenMeteoGeocodingResponse? response;
            var encodedCity = Uri.EscapeDataString(city);

            var url = $"v1/search?name={encodedCity}&count=1&language=en&format=json";

            try
            {
                response = await _http.GetFromJsonAsync<OpenMeteoGeocodingResponse>(url);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalApiException("External API error", "Open-Meteo Geocoding API", ex);
            }
            catch (JsonException ex)
            {
                throw new ExternalApiException("Invalid Json", "Open-Meteo Geocoding API", ex);
            }


            if (response?.Results is not { Count: > 0 })
                throw new CityNotFoundException();

            return _mapper.Map(response);
        }
    }
}
