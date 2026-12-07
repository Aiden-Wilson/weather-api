using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Concurrent;
using System.Threading.Channels;
using Weather_API.Models.Enums;
using Weather_API.Nomalizers;

namespace Weather_API.Cache
{
    public class WeatherRefreshQueue : IWeatherRefreshQueue
    {
        private readonly CityNormalizer _normalizer;
        private readonly Channel<WeatherRefreshRequest> _channel = Channel.CreateBounded<WeatherRefreshRequest>(100);

        private readonly ConcurrentDictionary<(string CityNomalized, DateOnly date, WeatherEndpointType endpointType), byte> 
            _scheduledOrRunning = new();

        public WeatherRefreshQueue( CityNormalizer cityNormalizer)
        {
            _normalizer = cityNormalizer;
        }

        public bool TryEnqueue(WeatherRefreshRequest request)
        {
            var key = CreateKey(request);

            if (!_scheduledOrRunning.TryAdd(key, 0))
            {
                return false;
            }

            if (!_channel.Writer.TryWrite(request))
            {
                _scheduledOrRunning.TryRemove(key, out _);
                return false;
            }

            return true;
        }

        public async Task<WeatherRefreshRequest> DequeueAsync(
            CancellationToken cancellationToken)
        {
            return await _channel.Reader.ReadAsync(cancellationToken);
        }

        public void MarkCompleted(WeatherRefreshRequest request)
        {
            var key = CreateKey(request);
            _scheduledOrRunning.TryRemove(key, out _);
        }

        private (string CityNormalized, DateOnly Date, WeatherEndpointType Endpoint) CreateKey (WeatherRefreshRequest request)
        {
            return  (
                _normalizer.Normalize(request.City),
                request.Date,
                request.EndpointType);
        }
    }
}
