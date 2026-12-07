using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Net.Http.Headers;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Weather_API.Dtos.ResponseDto;
using Weather_API.Mappers;
using Weather_API.Services;

namespace Weather_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableRateLimiting("per-ip")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        private readonly WeatherByDateResponseMapper _mapperByDate;

        private readonly WeatherByWeekResponseMapper _mapperByWeek;

        public WeatherController (IWeatherService weatherService, WeatherByDateResponseMapper mapperByDate, WeatherByWeekResponseMapper mapperByWeek)
        {
            _weatherService = weatherService;
            _mapperByDate = mapperByDate;
            _mapperByWeek = mapperByWeek;
        }

        [HttpGet("{city}")]
        [ProducesResponseType(typeof(WeatherByDateResponseDto), 200)]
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
            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";

            var responseDto = _mapperByDate.Map(weather, baseUrl);

            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(
                responseDto, 
                new JsonSerializerOptions(JsonSerializerDefaults.Web));

            var hash = SHA256.HashData(jsonBytes);
            var hashText = Convert.ToHexString(hash);

            var etag = $"W/\"{hashText}\"";
            Response.Headers.ETag = etag;
            Response.Headers.CacheControl = "public, max-age=30";

            
            var currentTag = EntityTagHeaderValue.Parse(etag);
            var clientTags = Request.GetTypedHeaders().IfNoneMatch;

            bool matches = clientTags?.Any(tag =>
                tag.Equals(EntityTagHeaderValue.Any) ||
                tag.Compare(currentTag, useStrongComparison: false)) == true;

            if(matches)
            {
                return StatusCode(StatusCodes.Status304NotModified);
            }

            return Ok(responseDto);
        }

        [HttpGet("{city}/week")]
        [ProducesResponseType(typeof(WeatherWeekResponseDto), 200)]
        public async Task<IActionResult> GetWeatherByWeek(
            [FromRoute] string city)
        {
            var weather = await _weatherService.Get7DaysWeatherAsync(city);
            var baseUrl = $"{Request.Scheme}://{Request.Host}{Request.PathBase}";


            var responseDto = _mapperByWeek.Map(weather, baseUrl);

            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(
                responseDto,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));

            var hash = SHA256.HashData(jsonBytes);
            var hashText = Convert.ToHexString(hash);

            var etag = $"W/\"{hashText}\"";
            Response.Headers.ETag = etag;
            Response.Headers.CacheControl = "public, max-age=30";


            var currentTag = EntityTagHeaderValue.Parse(etag);
            var clientTags = Request.GetTypedHeaders().IfNoneMatch;

            bool matches = clientTags?.Any(tag =>
                tag.Equals(EntityTagHeaderValue.Any) ||
                tag.Compare(currentTag, useStrongComparison: false)) == true;

            if (matches)
            {
                return StatusCode(StatusCodes.Status304NotModified);
            }

            return Ok(responseDto);
        }
    }
}

