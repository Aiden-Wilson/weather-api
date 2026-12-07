using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Text.Json;
using Weather_API.Dtos.ExternalApis;
using Weather_API.Exceptions;
using Weather_API.Mappers;
using Weather_API.Models;


namespace Weather_API.Resolvers
{
    public class CityResolver : ICityResolver
    {
        public string Source => "OpenMeteo Geocoding API";
        private readonly OpenMeteoLocationMapper _mapper;
        private readonly HttpClient _http;
        private readonly string _geocodingUrl;
        private readonly ILogger<CityResolver> _logger;

        public CityResolver(
            HttpClient http, 
            OpenMeteoLocationMapper mapper, 
            IConfiguration configuration, 
            ILogger<CityResolver> logger)
        {
            _http = http;
            _mapper = mapper;
            _logger = logger;
            _geocodingUrl = configuration["OpenMeteo:GeocodingUrl"]
                ?? throw new InvalidOperationException("OpenMeteo:GeocodingUrl is not set");
        }

        public async Task<Location> ResolveCityAsync(string city)
        {
            OpenMeteoGeocodingResponse? response;
            var endpoint = _geocodingUrl;
            var encodedCity = Uri.EscapeDataString(city);

            var url = $"{endpoint}?name={encodedCity}&count=1&language=en&format=json";

            try
            {
                _logger.LogInformation("Sending request to {Source} for {City}. Endpoint: {Endpoint}", Source, city, endpoint);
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
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                throw new ExternalApiException(
                    "External API timeout",
                    $"{Source} Weather API",
                    ex);
            }
            catch (TimeoutRejectedException ex)
            {
                throw new ExternalApiException(
                    "External API timeout",
                    $"{Source} Weather API",
                    ex);
            }
            catch (BrokenCircuitException ex)
            {
                throw new ExternalApiException("External API temporaly unavailable",
                    $"{Source} Weather API",
                    ex);
            }


            if (response?.Results is not { Count: > 0 })
                throw new CityNotFoundException(Source);
            
            OpenMeteoLocation location = response.Results.First();
            return _mapper.Map(location);
        }
    }
}
