using DriverSearch.Models;

namespace DriverSearch.Algorithms
{
    public class GridBasedAlgorithm : IDriverSearchAlgorithm
    {
        public string AlgorithmName => "Grid Based";
        private readonly int _cellSize;

        public GridBasedAlgorithm(int cellSize = 20)
        {
            _cellSize = cellSize;
        }

        public List<SearchResult> FindNearestDrivers(
            List<Driver> drivers,
            int targetX,
            int targetY,
            int count = 5)
        {
            if (drivers == null || drivers.Count == 0 || count <= 0)
                return new List<SearchResult>();

            // Построение сетки
            var grid = new Dictionary<(int, int), List<Driver>>();
            foreach (var driver in drivers)
            {
                int cellX = driver.X / _cellSize;
                int cellY = driver.Y / _cellSize;
                var key = (cellX, cellY);

                if (!grid.ContainsKey(key))
                    grid[key] = new List<Driver>();

                grid[key].Add(driver);
            }

            // Поиск в расширяющихся кругах
            int targetCellX = targetX / _cellSize;
            int targetCellY = targetY / _cellSize;
            var results = new List<SearchResult>();
            int radius = 0;

            while (results.Count < count && radius <= 3)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        var key = (targetCellX + dx, targetCellY + dy);
                        if (grid.ContainsKey(key))
                        {
                            foreach (var driver in grid[key])
                            {
                                double distance = GetDistance(
                                    driver.X, driver.Y, targetX, targetY);
                                results.Add(new SearchResult(driver, distance));
                            }
                        }
                    }
                }

                results = results.OrderBy(r => r.Distance).Take(count).ToList();
                radius++;
            }

            return results;
        }

        private double GetDistance(int x1, int y1, int x2, int y2)
        {
            return Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
        }
    }
}