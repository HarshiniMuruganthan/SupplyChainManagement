
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SupplyChain.Tests
{
    [TestFixture]
    public class ReportServiceTests
    {
        private Mock<IReportDao> _reportDao = null!;
        private ReportService _reportService = null!;

        [SetUp]
        public void Setup()
        {
            _reportDao = new Mock<IReportDao>();
            _reportService = new ReportService(_reportDao.Object);
        }

        [Test]
        public async Task GetCarrierDeliveryPerformance_ReturnsReports()
        {
            IReadOnlyList<CarrierDeliveryReport> reports =
                new List<CarrierDeliveryReport>
                {
                    new CarrierDeliveryReport(),
                    new CarrierDeliveryReport()
                };

            _reportDao.Setup(x =>
                x.GetCarrierDeliveryPerformanceAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(reports);

            var result =
                await _reportService.GetCarrierDeliveryPerformanceAsync();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAverageTransitTimeByRoute_ReturnsReports()
        {
            IReadOnlyList<RouteTransitReport> reports =
                new List<RouteTransitReport>
                {
                    new RouteTransitReport()
                };

            _reportDao.Setup(x =>
                x.GetAverageTransitTimeByRouteAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(reports);

            var result =
                await _reportService.GetAverageTransitTimeByRouteAsync();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task GetExceptionSummaryByType_ReturnsReports()
        {
            IReadOnlyList<ExceptionSummaryReport> reports =
                new List<ExceptionSummaryReport>
                {
                    new ExceptionSummaryReport(),
                    new ExceptionSummaryReport()
                };

            _reportDao.Setup(x =>
                x.GetExceptionSummaryByTypeAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(reports);

            var result =
                await _reportService.GetExceptionSummaryByTypeAsync();

            Assert.That(result.Count, Is.EqualTo(2));
        }
    }
}
