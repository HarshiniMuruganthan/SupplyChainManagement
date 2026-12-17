
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    public class ExceptionCaseServiceTests
    {
        private Mock<IExceptionCaseDao> _exceptionDao = null!;
        private Mock<IShipmentDao> _shipmentDao = null!;

        private ExceptionCaseService _service = null!;

        [SetUp]
        public void Setup()
        {
            _exceptionDao = new Mock<IExceptionCaseDao>();
            _shipmentDao = new Mock<IShipmentDao>();

            _service = new ExceptionCaseService(
                _exceptionDao.Object,
                _shipmentDao.Object);
        }

        // 1. Open an exception for an existing shipment.
        [Test]
        public async Task OpenExceptionAsync_ValidData_Succeeds()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1
                });

            _exceptionDao
                .Setup(x => x.OpenIfNotExistsAsync(
                    It.IsAny<ExceptionCase>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(101);

            int result = await _service.OpenExceptionAsync(
                1, "Delay", "Shipment delayed");

            Assert.That(result, Is.EqualTo(101));

            _exceptionDao.Verify(x => x.OpenIfNotExistsAsync(
                It.Is<ExceptionCase>(e =>
                    e.ShipmentId == 1 &&
                    e.ExceptionType == "Delay" &&
                    e.Status == "Open"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        // 2. Resolve an existing open exception.
        [Test]
        public async Task ResolveExceptionAsync_OpenException_Succeeds()
        {
            _exceptionDao
                .Setup(x => x.GetByIdAsync(
                    10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ExceptionCase
                {
                    ExceptionId = 10,
                    Status = "Open"
                });

            _exceptionDao
                .Setup(x => x.ResolveAsync(
                    10,
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            await _service.ResolveExceptionAsync(10);

            _exceptionDao.Verify(x => x.ResolveAsync(
                10,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        // 3. Automatically open delay exceptions for overdue shipments.
        [Test]
        public async Task CheckOverdueShipmentsAsync_OverdueShipments_CreatesDelayExceptions()
        {
            List<Shipment> shipments = new List<Shipment>
            {
                new Shipment
                {
                    ShipmentId = 1,
                    ETA = DateTime.Now.AddHours(-30)
                },
                new Shipment
                {
                    ShipmentId = 2,
                    ETA = DateTime.Now.AddHours(-48)
                }
            };

            _shipmentDao
                .Setup(x => x.GetOverdueShipmentsAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipments);

            _exceptionDao
                .Setup(x => x.OpenIfNotExistsAsync(
                    It.IsAny<ExceptionCase>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(101);

            int result = await _service.CheckOverdueShipmentsAsync();

            Assert.That(result, Is.EqualTo(2));

            _exceptionDao.Verify(x => x.OpenIfNotExistsAsync(
                It.Is<ExceptionCase>(e =>
                    e.ExceptionType == "Delay" &&
                    e.Status == "Open"),
                It.IsAny<CancellationToken>()), Times.Exactly(2));
        }
    }
}
