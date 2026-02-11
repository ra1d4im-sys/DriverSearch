using NUnit.Framework;
using DriverSearch.Algorithms;
using DriverSearch.Models;

namespace DriverSearch.Tests
{
    [TestFixture]
    public class SearchAlgorithmTests
    {
        private List<Driver> _drivers;

        [SetUp]
        public void Setup()
        {
            _drivers = new List<Driver>
            {
                new Driver(1, 0, 0),
                new Driver(2, 10, 10),
                new Driver(3, 5, 5),
                new Driver(4, 20, 20),
                new Driver(5, 1, 1),
                new Driver(6, 100, 100)
            };
        }

        [Test]
        [TestCaseSource(nameof(GetAlgorithms))]
        public void FindNearestDrivers_ReturnsCorrectCount(IDriverSearchAlgorithm algorithm)
        {
            var result = algorithm.FindNearestDrivers(_drivers, 0, 0, 3);
            Assert.That(result.Count, Is.EqualTo(3));
        }

        [Test]
        [TestCaseSource(nameof(GetAlgorithms))]
        public void FindNearestDrivers_ReturnsNearestFirst(IDriverSearchAlgorithm algorithm)
        {
            var result = algorithm.FindNearestDrivers(_drivers, 0, 0, 2);
            Assert.That(result[0].Driver.Id, Is.EqualTo(1)); // (0,0)
            Assert.That(result[1].Driver.Id, Is.EqualTo(5)); // (1,1)
        }

        [Test]
        [TestCaseSource(nameof(GetAlgorithms))]
        public void FindNearestDrivers_EmptyList_ReturnsEmpty(IDriverSearchAlgorithm algorithm)
        {
            var result = algorithm.FindNearestDrivers(new List<Driver>(), 0, 0);
            Assert.That(result, Is.Empty);
        }

        private static IEnumerable<IDriverSearchAlgorithm> GetAlgorithms()
        {
            yield return new FullScanAlgorithm();
            yield return new PriorityQueueAlgorithm();
            yield return new GridBasedAlgorithm();
        }
    }
}