using DriverSearch.Models;

namespace DriverSearch.Algorithms
{
    public interface IDriverSearchAlgorithm
    {
        string AlgorithmName { get; }
        List<SearchResult> FindNearestDrivers(
            List<Driver> drivers,
            int targetX,
            int targetY,
            int count = 5);
    }
}