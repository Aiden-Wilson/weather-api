using Weather_API.Dtos.ResponseDto;
using Weather_API.Models;

namespace Weather_API.Services
{
    public interface IWeatherService
    {
        Task<ForecastDailyResult> GetWeatherByDateAsync(string сity, DateOnly date);
        Task<ForecastWeekResult> Get7DaysWeatherAsync(string сity);
    }
}
