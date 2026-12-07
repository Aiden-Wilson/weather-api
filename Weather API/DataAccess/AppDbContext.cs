using Microsoft.EntityFrameworkCore;
using Weather_API.DataAccess.Entities;
using Weather_API.Models.Enums;

namespace Weather_API.DataAcceses
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
        {
        }

        public DbSet<WeatherRequestStats> WeatherRequestStats => Set<WeatherRequestStats>();
        public DbSet<DailyStats> DailyStats => Set<DailyStats>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<WeatherRequestStats>(entity =>
            {
                entity.HasIndex(x => x.TimestampUtc);
                entity.HasIndex(x => new { x.City, x.Date });
                entity.Property(x => x.Endpoint)
                    .HasConversion(
                        endpoint => endpoint.ToString().ToLowerInvariant(),
                        text => Enum.Parse<WeatherEndpointType>(text, true));
            });

            modelBuilder.Entity<DailyStats>(entity =>
            {
                entity.HasKey(x => new { x.Date, x.City });
            });
        }
    }
}
