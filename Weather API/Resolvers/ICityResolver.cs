using Weather_API.Models;

namespace Weather_API.Resolvers
{
    public interface ICityResolver
    {
        Task<Location> ResolveCityAsync(string city);
    }
}
