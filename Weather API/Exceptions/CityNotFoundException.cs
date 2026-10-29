namespace Weather_API.Exceptions
{
    public class CityNotFoundException : Exception
    {
        public CityNotFoundException() : base("City not found")
        {
        }
    }
}
