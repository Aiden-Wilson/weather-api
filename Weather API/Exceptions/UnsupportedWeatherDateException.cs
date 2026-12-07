namespace Weather_API.Exceptions
{
    public class UnsupportedWeatherDateException : Exception
    {
        public string ApiName { get; }
        public UnsupportedWeatherDateException(string apiName) : base ("Date is outside the supported range")
        {
            ApiName = apiName;
        }
    }
}
