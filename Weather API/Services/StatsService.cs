using Weather_API.DataAccess.Repository;
using Weather_API.Dtos.ResponseDto;

namespace Weather_API.Services
{
    public class StatsService : IStatsService
    {
        private readonly IRequestRepository _repository;
        public StatsService(IRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CityStatsDto>> GetTopCitiesAsync(DateOnly from, DateOnly to, int limit)
        {
            if (from > to)
            {
                throw new ArgumentException("Начальная дата больше конечной");
            }
            if (limit <= 0)
            {
                throw new ArgumentException(nameof(limit));
            }

            return await _repository.GetTopCitiesAsync(from, to, limit);
        }

        public async Task<List<WeatherRequestStatsDto>> GetWeatherRequestsAsync(
            DateOnly from,
            DateOnly to,
            int page,
            int pageSize)
        {
            if (from > to)
            {
                throw new ArgumentException("Начальная дата больше конечной");
            }
            if (page <= 0)
            {
                throw new ArgumentException(nameof(page));
            }
            if (pageSize <= 0)
            {
                throw new ArgumentException(nameof(page));
            }


            return await _repository.GetWeatherRequestsAsync(
                from,
                to,
                page,
                pageSize); ;
        }
    }
}
