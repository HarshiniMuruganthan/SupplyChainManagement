
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    public class ReportServiceTests
    {
        private Mock<IReportDao> _reportDao = null!;
        private ReportService _service = null!;

        [SetUp]
        public void Setup()
        {
            _reportDao = new Mock<IReportDao>();
            _service = new ReportService(_reportDao.Object);
        }

        [Test]
        public async Task GetCarrierDeliveryPerformanceAsync_ReturnsReports()
        {
            // Arrange
            List<CarrierDeliveryReport> reports =
                new List<CarrierDeliveryReport>
                {
                    new CarrierDeliveryReport
                    {
                        CarrierId = 1,
                        CarrierName = "BlueDart Logistics",
                        TotalDeliveredShipments = 10,
                        OnTimeDeliveries = 8,
                        LateDeliveries = 2,
                        OnTimeDeliveryPercentage = 80
                    }
                };

            _reportDao
                .Setup(x => x.GetCarrierDeliveryPerformanceAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(reports);

            // Act
            var result =
                await _service.GetCarrierDeliveryPerformanceAsync();

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].CarrierName,
                Is.EqualTo("BlueDart Logistics"));
            Assert.That(result[0].OnTimeDeliveryPercentage,
                Is.EqualTo(80));

            _reportDao.Verify(x =>
                x.GetCarrierDeliveryPerformanceAsync(
                    It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetAverageTransitTimeByRouteAsync_ReturnsReports()
        {
            // Arrange
            List<RouteTransitReport> reports =
                new List<RouteTransitReport>
                {
                    new RouteTransitReport
                    {
                        OriginHubId = 1,
                        OriginHub = "Chennai Hub",
                        DestinationHubId = 2,
                        DestinationHub = "Bangalore Hub",
                        TotalDeliveredShipments = 5,
                        AverageTransitHours = 24
                    }
                };

            _reportDao
                .Setup(x => x.GetAverageTransitTimeByRouteAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(reports);

            // Act
            var result =
                await _service.GetAverageTransitTimeByRouteAsync();

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].OriginHub,
                Is.EqualTo("Chennai Hub"));
            Assert.That(result[0].AverageTransitHours,
                Is.EqualTo(24));

            _reportDao.Verify(x =>
                x.GetAverageTransitTimeByRouteAsync(
                    It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetExceptionSummaryByTypeAsync_ReturnsReports()
        {
            // Arrange
            List<ExceptionSummaryReport> reports =
                new List<ExceptionSummaryReport>
                {
                    new ExceptionSummaryReport
                    {
                        ExceptionType = "Delay",
                        TotalExceptions = 5,
                        OpenExceptions = 2,
                        ResolvedExceptions = 3
                    }
                };

            _reportDao
                .Setup(x => x.GetExceptionSummaryByTypeAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(reports);

            // Act
            var result =
                await _service.GetExceptionSummaryByTypeAsync();

            // Assert
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].ExceptionType,
                Is.EqualTo("Delay"));
            Assert.That(result[0].OpenExceptions,
                Is.EqualTo(2));

            _reportDao.Verify(x =>
                x.GetExceptionSummaryByTypeAsync(
                    It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
