using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Weather_API.Dtos.ResponseDto;
using Weather_API.Services;

namespace Weather_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableRateLimiting("per-ip")]
    public class StatsController : ControllerBase
    {
        private readonly IStatsService _statsService;

        public StatsController(IStatsService statsService)
        {
            _statsService = statsService;
        }


        [HttpGet("top-cities")]
        [ProducesResponseType(typeof(List<CityStatsDto>), 200)]
        public async Task<IActionResult> GetTopCities(
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            [FromQuery] int limit = 10)
        {
            if (from > to)
            {
                return BadRequest(new
                {
                    error = "The start date must not be later than the end date"
                });
            }
            if (limit <= 0)
            {
                return BadRequest(new
                {
                    error = "Limit must be greater than zero"
                });
            }

            var stats = await _statsService.GetTopCitiesAsync(from, to, limit);
            return Ok(stats);
        }

        [HttpGet("requests")]
        [ProducesResponseType(typeof(List<WeatherRequestStatsDto>), 200)]
        public async Task<IActionResult> GetRequest(
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 1)
        {
            if (from > to)
            {
                return BadRequest(new
                {
                    error = "The start date must not be later than the end date"
                });
            }
            if (page <= 0)
            {
                return BadRequest(new
                {
                    error = "Page must be greater than zero"
                });
            }
            if (pageSize <= 0)
            {
                return BadRequest(new
                {
                    error = "PageSize must be greater than zero"
                });
            }

            var statsRequests = await _statsService.GetWeatherRequestsAsync(
                from,
                to,
                page,
                pageSize);

            return Ok(statsRequests);
        }
    }
}
