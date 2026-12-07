using Microsoft.EntityFrameworkCore;
using Weather_API.DataAcceses;

using Weather_API.DataAccess.Entities;
using Weather_API.Dtos.ResponseDto;

namespace Weather_API.DataAccess.Repository
{
    public class RequestRepository : IRequestRepository
    {
        private readonly AppDbContext _dbContext;
        public RequestRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task SaveStatsAsync(WeatherRequestStats requestStats)
        {
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();
            _dbContext.Add(requestStats);

            var requestDate = DateOnly.FromDateTime(requestStats.TimestampUtc);

            await IncrementDailyStatsAsync(requestDate, requestStats.City);
            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        public async Task IncrementDailyStatsAsync(DateOnly dateOnly, string City)
        {
            await _dbContext.Database.ExecuteSqlAsync($"""
                INSERT INTO "DailyStats" ("Date", "City", "Count")
                VALUES ({dateOnly}, {City}, 1)
                ON CONFLICT ("Date", "City")
                DO UPDATE SET "Count" = "DailyStats"."Count" + 1;
                """);
        }

        public async Task<List<CityStatsDto>> GetTopCitiesAsync(
            DateOnly from,
            DateOnly to,
            int limit)
        {
            if (from > to)
            {
                throw new ArgumentException("Начальная дата больше конечной");
            }
            if (limit <= 0)
            {
                throw new ArgumentException(nameof(limit));
            }

            var stats = await _dbContext.DailyStats
                .AsNoTracking()
                .Where(d => d.Date >= from && d.Date <= to)
                .GroupBy(d => d.City)
                .Select(g => new CityStatsDto
                {
                    City = g.Key,
                    Count = g.Sum(d => d.Count)
                })
                .OrderByDescending(d => d.Count)
                .Take(limit)
                .ToListAsync();
            return stats;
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

            var fromDate = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var toDate = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

            var statsRequests = await _dbContext.WeatherRequestStats
                .AsNoTracking()
                .Where(r => r.TimestampUtc >= fromDate && r.TimestampUtc <= toDate)
                .OrderBy(r => r.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new WeatherRequestStatsDto
                {
                    Id = x.Id,
                    TimestampUtc = x.TimestampUtc,
                    Endpoint = x.Endpoint.ToString().ToLowerInvariant(),
                    City = x.City,
                    Date = x.Date,
                    CacheHit = x.CacheHit,
                    StatusCode = x.StatusCode,
                    LatencyMs = x.LatencyMs
                })
                .ToListAsync();
            return statsRequests;
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
