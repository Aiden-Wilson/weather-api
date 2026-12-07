using Weather_API.Dtos.ResponseDto;

namespace Weather_API.Services
{
    public interface IStatsService
    {
        Task<List<CityStatsDto>> GetTopCitiesAsync(
            DateOnly from,
            DateOnly to,
            int limit);

        Task<List<WeatherRequestStatsDto>> GetWeatherRequestsAsync(
            DateOnly from,
            DateOnly to,
            int page,
            int pageSize);
    }
}
