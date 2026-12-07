namespace Weather_API.Exceptions
{
    public class CityNotFoundException : Exception
    {
        public string ApiName { get; }
        public CityNotFoundException(string apiName) : base("City not found")
        {
            ApiName = apiName;
        }
    }
}
