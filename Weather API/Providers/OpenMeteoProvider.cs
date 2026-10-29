using System.Text.Json;
using Weather_API.Dtos.ExternalApis;
using Weather_API.Exceptions;
using Weather_API.Mappers;
using Weather_API.Models;

namespace Weather_API.Providers
{
    public class OpenMeteoProvider : IWeatherProvider
    {
        public string Source => "Open-Meteo";
        private readonly HttpClient _httpClient;
        private readonly OpenMeteoWeatherMapper _mapper;
        public OpenMeteoProvider(HttpClient httpClient, OpenMeteoWeatherMapper mapper)
        {
            _httpClient = httpClient;
            _mapper = mapper;
        }
        public async Task<WeatherForecast> GetByCoordsAsync(Coordinates coordinates, DateOnly date)
        {
            OpenMeteoWeatherResponse? response;

            var url = $"v1/forecast?" +
                      $"latitude={coordinates.Latitude}" +
                      $"&longitude={coordinates.Longitude}" +
                      $"&daily=temperature_2m_mean," +
                      $"weather_code" +
                      $"&start_date={date.ToString("yyyy-MM-dd")}" +
                      $"&end_date={date.ToString("yyyy-MM-dd")}";
            try
            {
                response = await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(url);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalApiException("External API error", $"{Source} Weather API", ex);
            }
            catch (JsonException ex)
            {
                throw new ExternalApiException("Invalid Json", $"{Source} Weather API", ex);
            }


            if (response?.Daily is not
                {
                    Time: { Count: > 0 },
                    TemperatureMean: { Count: > 0 },
                    WeatherCode: { Count: > 0}
                })
            {
                throw new ExternalApiException("Invalid weather data", $"{Source} Weather API");
            }

            if (response.Daily.Time.Count != response.Daily.TemperatureMean.Count ||
                response.Daily.Time.Count != response.Daily.WeatherCode.Count)
            {
                throw new ExternalApiException("Invalid weather data", $"{Source} Weather API");
            }

            return _mapper.Map(response);
        }

        public async Task<List<WeatherForecast>> Get7DaysByCoordsAsync(Coordinates coordinates)
        {
            var url = $"v1/forecast?" +
                $"latitude={coordinates.Latitude}" +
                $"&longitude={coordinates.Longitude}" +
                $"&daily=temperature_2m_mean," +
                $"weather_code";

            var response = await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(url);

            try
            {
                response = await _httpClient.GetFromJsonAsync<OpenMeteoWeatherResponse>(url);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalApiException("External API error", $"{Source} Weather API", ex);
            }
            catch (JsonException ex)
            {
                throw new ExternalApiException("Invalid Json", $"{Source} Weather API", ex);
            }


            if (response?.Daily is not
                {
                    Time: { Count: > 0 },
                    TemperatureMean: { Count: > 0 },
                    WeatherCode: { Count: > 0 }
                })
            {
                throw new ExternalApiException("Invalid weather data", $"{Source} Weather API");
            }

            if (response.Daily.Time.Count != response.Daily.TemperatureMean.Count ||
                response.Daily.Time.Count != response.Daily.WeatherCode.Count)
            {
                throw new ExternalApiException("Invalid weather data", $"{Source} Weather API");
            }

            return _mapper.MapRange(response);
        }
    }
}
