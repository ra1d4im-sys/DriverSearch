using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using DriverSearch.Algorithms;
using DriverSearch.Models;

namespace DriverSearch.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn]
    public class SearchAlgorithmBenchmarks
    {
        private List<Driver> _drivers100;
        private List<Driver> _drivers1000;
        private List<Driver> _drivers10000;

        private FullScanAlgorithm _fullScan;
        private PriorityQueueAlgorithm _priorityQueue;
        private GridBasedAlgorithm _gridBased;

        [Params(100, 1000, 10000)]
        public int DriverCount;

        [GlobalSetup]
        public void Setup()
        {
            _fullScan = new FullScanAlgorithm();
            _priorityQueue = new PriorityQueueAlgorithm();
            _gridBased = new GridBasedAlgorithm(50);

            _drivers100 = GenerateDrivers(100);
            _drivers1000 = GenerateDrivers(1000);
            _drivers10000 = GenerateDrivers(10000);
        }

        private List<Driver> GenerateDrivers(int count)
        {
            var drivers = new List<Driver>();
            var random = new Random(42);

            for (int i = 0; i < count; i++)
            {
                drivers.Add(new Driver(
                    i,
                    random.Next(0, 1000),
                    random.Next(0, 1000)));
            }

            return drivers;
        }

        private List<Driver> GetDrivers()
        {
            return DriverCount switch
            {
                100 => _drivers100,
                1000 => _drivers1000,
                10000 => _drivers10000,
                _ => _drivers100
            };
        }

        [Benchmark]
        public void FullScan() => _fullScan.FindNearestDrivers(GetDrivers(), 500, 500, 5);

        [Benchmark]
        public void PriorityQueue() => _priorityQueue.FindNearestDrivers(GetDrivers(), 500, 500, 5);

        [Benchmark]
        public void GridBased() => _gridBased.FindNearestDrivers(GetDrivers(), 500, 500, 5);

        public static void Main(string[] args)
        {
            BenchmarkRunner.Run<SearchAlgorithmBenchmarks>();
        }
    }
}