namespace Weather_API.Nomalizers
{
    public class CityNormalizer
    {
        public string Normalize(string city)
        {
            city = city.Trim();
            city = city.ToLowerInvariant();
            var words = city.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            city = string.Join(" ", words);
            return city;
        }
    }
}
