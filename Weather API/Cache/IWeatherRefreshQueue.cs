namespace Weather_API.Cache
{
    public interface IWeatherRefreshQueue
    {
        bool TryEnqueue(WeatherRefreshRequest request);

        Task<WeatherRefreshRequest> DequeueAsync(
            CancellationToken cancellationToken);

        void MarkCompleted(WeatherRefreshRequest request);
    }
}
