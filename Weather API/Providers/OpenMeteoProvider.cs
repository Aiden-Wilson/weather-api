using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Globalization;
using System.Text.Json;
using Weather_API.Dtos.ExternalApis;
using Weather_API.Exceptions;
using Weather_API.Mappers;
using Weather_API.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Weather_API.Providers
{
    public class OpenMeteoProvider : IWeatherProvider
    {
        public string Source => "OpenMeteo";
        private readonly string _forecastUrl;
        private readonly string _archiveUrl;
        private readonly HttpClient _httpClient;
        private readonly OpenMeteoWeatherMapper _mapper;
        private readonly ILogger<OpenMeteoProvider> _logger;
        public OpenMeteoProvider(
            HttpClient httpClient,
            OpenMeteoWeatherMapper mapper,
            IConfiguration configuration,
            ILogger<OpenMeteoProvider> logger)
        {
            _httpClient = httpClient;
            _mapper = mapper;
            _logger = logger;
            _forecastUrl = configuration["OpenMeteo:ForecastUrl"]
                ?? throw new InvalidOperationException("OpenMeteo:ForecastUrl is not set ");
            _archiveUrl = configuration["OpenMeteo:ArchiveUrl"]
                ?? throw new InvalidOperationException("OpenMeteo:ArchiveUrl is not set");
        }
        public async Task<WeatherForecast> GetByCoordsAsync(Coordinates coordinates, DateOnly date)
        {
            OpenMeteoWeatherResponse? response;

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (date < new DateOnly(1940, 1, 1) ||
                    date > today.AddDays(15))
            {
                throw new UnsupportedWeatherDateException(Source);
            }

            bool useArchive = UseArchive(date);

            var endpoint = useArchive ? _archiveUrl : _forecastUrl;

            var url = $"{endpoint}?" +
              $"latitude={coordinates.Latitude.ToString(CultureInfo.InvariantCulture)}" +
              $"&longitude={coordinates.Longitude.ToString(CultureInfo.InvariantCulture)}" +
              $"&daily=temperature_2m_mean," +
              $"weather_code" +
              $"&start_date={date.ToString("yyyy-MM-dd")}" +
              $"&end_date={date.ToString("yyyy-MM-dd")}";

            try
            {
                _logger.LogInformation("Sending request to {Source} for date {Date}. Endpoint {Endpoint}", Source, date, endpoint);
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
            OpenMeteoDaily daily = response.Daily;
            return _mapper.Map(daily);
        }

        public async Task<List<WeatherForecast>> Get7DaysByCoordsAsync(Coordinates coordinates)
        {
            var endpoint = _forecastUrl;
            var url = $"{endpoint}?" +
                $"latitude={coordinates.Latitude.ToString(CultureInfo.InvariantCulture)}" +
                $"&longitude={coordinates.Longitude.ToString(CultureInfo.InvariantCulture)}" +
                $"&daily=temperature_2m_mean," +
                $"weather_code";

            OpenMeteoWeatherResponse? response;

            try
            {
                _logger.LogInformation("Sending request to {Source}. Endpoint {Endpoint}", Source, endpoint);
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
            OpenMeteoDaily daily = response.Daily;

            return _mapper.MapRange(daily);
        }

        private static bool UseArchive(DateOnly date)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (date < today.AddDays(-92))
            {
                return true;
            }
            return false;
        }
    }
}
