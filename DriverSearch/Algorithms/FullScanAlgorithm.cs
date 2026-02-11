using DriverSearch.Models;

namespace DriverSearch.Algorithms
{
    public class FullScanAlgorithm : IDriverSearchAlgorithm
    {
        public string AlgorithmName => "Full Scan";

        public List<SearchResult> FindNearestDrivers(
            List<Driver> drivers,
            int targetX,
            int targetY,
            int count = 5)
        {
            if (drivers == null || drivers.Count == 0 || count <= 0)
                return new List<SearchResult>();

            return drivers
                .Select(d => new SearchResult(d, GetDistance(d.X, d.Y, targetX, targetY)))
                .OrderBy(r => r.Distance)
                .Take(count)
                .ToList();
        }

        private double GetDistance(int x1, int y1, int x2, int y2)
        {
            return Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
        }
    }
}