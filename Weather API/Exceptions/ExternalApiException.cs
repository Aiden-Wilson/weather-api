namespace Weather_API.Exceptions
{
    public class ExternalApiException : Exception
    {
        public string ApiName { get; }
        public  ExternalApiException(string message, string apiName, Exception innerException) : base(message, innerException)
        {
            ApiName = apiName;
        }

        public ExternalApiException(string message, string apiName) : base(message)
        {
            ApiName = apiName;
        }
    }
}
