using Weather_API.Models;

namespace Weather_API.Providers
{
    public interface IWeatherProvider
    {
        string Source { get; }
        Task<WeatherForecast> GetByCoordsAsync(Coordinates coordinate, DateOnly date);

        Task<List<WeatherForecast>> Get7DaysByCoordsAsync(Coordinates coordinates);
    }
}
