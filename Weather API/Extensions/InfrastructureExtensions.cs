using Microsoft.EntityFrameworkCore;
using Npgsql;
using Weather_API.DataAcceses;
using Weather_API.DataAccess;

namespace Weather_API.Extensions
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            var sqlConStringBuilder = new NpgsqlConnectionStringBuilder(configuration.GetConnectionString("DefaultConnection"))
            {
                Password = configuration["Database:Password"],
                Username = configuration["Database:Username"]
            };

            services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(sqlConStringBuilder.ConnectionString));
            return services;
        }
    }
}
