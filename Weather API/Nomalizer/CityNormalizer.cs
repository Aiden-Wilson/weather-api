namespace Weather_API.Nomalizer
{
    public class CityNormalizer
    {
        public string CityNormalize(string city)
        {
            city = city.Trim();
            city = city.ToLowerInvariant();
            return city;
        }
    }
}
