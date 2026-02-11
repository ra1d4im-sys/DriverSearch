namespace DriverSearch.Models
{
    public class SearchResult
    {
        public Driver Driver { get; set; }
        public double Distance { get; set; }

        public SearchResult(Driver driver, double distance)
        {
            Driver = driver;
            Distance = distance;
        }
    }
}