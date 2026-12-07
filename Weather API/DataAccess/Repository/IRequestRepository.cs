using Weather_API.DataAccess.Entities;
using Weather_API.Dtos.ResponseDto;

namespace Weather_API.DataAccess.Repository
{
    public interface IRequestRepository
    {
        Task SaveAsync();
        Task IncrementDailyStatsAsync(DateOnly date, string City);
        Task<List<CityStatsDto>> GetTopCitiesAsync(
            DateOnly from,
            DateOnly to,
            int limit);
        Task<List<WeatherRequestStatsDto>> GetWeatherRequestsAsync(
            DateOnly from,
            DateOnly to,
            int page,
            int pageSize);

        Task SaveStatsAsync(WeatherRequestStats requestStats);
    }
}
