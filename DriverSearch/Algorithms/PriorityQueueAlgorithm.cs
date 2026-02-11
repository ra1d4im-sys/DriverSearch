using DriverSearch.Models;

namespace DriverSearch.Algorithms
{
    public class PriorityQueueAlgorithm : IDriverSearchAlgorithm
    {
        public string AlgorithmName => "Priority Queue";

        public List<SearchResult> FindNearestDrivers(
            List<Driver> drivers,
            int targetX,
            int targetY,
            int count = 5)
        {
            if (drivers == null || drivers.Count == 0 || count <= 0)
                return new List<SearchResult>();

            var queue = new List<SearchResult>();
            var comparer = Comparer<SearchResult>.Create((a, b) =>
                b.Distance.CompareTo(a.Distance));

            foreach (var driver in drivers)
            {
                double distance = GetDistance(driver.X, driver.Y, targetX, targetY);
                var result = new SearchResult(driver, distance);

                queue.Add(result);
                queue.Sort(comparer);

                if (queue.Count > count)
                    queue.RemoveAt(queue.Count - 1);
            }

            return queue.OrderBy(r => r.Distance).ToList();
        }

        private double GetDistance(int x1, int y1, int x2, int y2)
        {
            return Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
        }
    }
}