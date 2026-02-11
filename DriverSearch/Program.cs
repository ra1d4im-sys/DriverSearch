using DriverSearch.Algorithms;
using DriverSearch.Models;

namespace DriverSearch
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Алгоритм поиска водителей");
            Console.WriteLine("============================\n");

            // Создание тестовых данных
            var drivers = new List<Driver>();
            var random = new Random(42);

            for (int i = 0; i < 1000; i++)
            {
                drivers.Add(new Driver(
                    i,
                    random.Next(0, 1000),
                    random.Next(0, 1000)));
            }

            // Тестирование алгоритмов
            var algorithms = new IDriverSearchAlgorithm[]
            {
                new FullScanAlgorithm(),
                new PriorityQueueAlgorithm(),
                new GridBasedAlgorithm()
            };

            int targetX = 500, targetY = 500;

            foreach (var algorithm in algorithms)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var result = algorithm.FindNearestDrivers(drivers, targetX, targetY, 5);
                sw.Stop();

                Console.WriteLine($"{algorithm.AlgorithmName}:");
                Console.WriteLine($"  Time: {sw.ElapsedTicks} ticks");
                Console.WriteLine($"  Found {result.Count} drivers");

                foreach (var r in result.Take(3))
                {
                    Console.WriteLine($"    Driver {r.Driver.Id}: " +
                        $"({r.Driver.X}, {r.Driver.Y}) - {r.Distance:F2}");
                }
                Console.WriteLine();
            }
        }
    }
}