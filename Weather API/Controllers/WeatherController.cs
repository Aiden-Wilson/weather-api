using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using Weather_API.Mappers;
using Weather_API.Services;

namespace Weather_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWeatherService _weatherService;
        private readonly WeatherByDateResponseMapper _mapperByDate;

        private readonly WeatherByWeekResponseMapper _mapperByWeek;

        public WeatherController(IHttpClientFactory httpClientFactory, IWeatherService weatherService, WeatherByDateResponseMapper mapperByDate, WeatherByWeekResponseMapper mapperByWeek)
        {
            _httpClientFactory = httpClientFactory;
            _weatherService = weatherService;
            _mapperByDate = mapperByDate;
            _mapperByWeek = mapperByWeek;
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeatherByDate(
            [FromRoute] string city,
            [FromQuery] string date)
        {
            if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                return BadRequest(new
                {
                    error = "Invalid date format"
                });
            }

            var weather = await _weatherService.GetWeatherByDateAsync(city, parsedDate);

            return Ok(_mapperByDate.Map(weather));
        }

        [HttpGet("{city}/week")]
        public async Task<IActionResult> GetWeatherByWeek(
            [FromRoute] string city)
        {
            var weather = await _weatherService.Get7DaysWeatherAsync(city);

            return Ok(_mapperByWeek.Map(weather));
        }
    }
}

