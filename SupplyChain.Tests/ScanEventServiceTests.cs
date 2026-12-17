
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    public class ScanEventServiceTests
    {
        private Mock<IScanEventDao> _scanEventDao = null!;
        private Mock<IShipmentDao> _shipmentDao = null!;
        private Mock<IHubDao> _hubDao = null!;

        private ScanEventService _service = null!;

        [SetUp]
        public void Setup()
        {
            _scanEventDao = new Mock<IScanEventDao>();
            _shipmentDao = new Mock<IShipmentDao>();
            _hubDao = new Mock<IHubDao>();

            _service = new ScanEventService(
                _scanEventDao.Object,
                _shipmentDao.Object,
                _hubDao.Object);
        }

        // 1. Valid scan should be recorded.
        [Test]
        public async Task RecordScanAsync_ValidScan_Succeeds()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1,
                    OriginHubId = 10,
                    DestinationHubId = 20,
                    Status = "Created"
                });

            _hubDao
                .Setup(x => x.GetByIdAsync(
                    10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Hub { HubId = 10 });

            _scanEventDao
                .Setup(x => x.RecordScanAsync(
                    It.IsAny<ScanEvent>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            int result = await _service.RecordScanAsync(
                1, 10, "Departure");

            Assert.That(result, Is.EqualTo(1));

            _scanEventDao.Verify(x => x.RecordScanAsync(
                It.Is<ScanEvent>(s =>
                    s.ShipmentId == 1 &&
                    s.HubId == 10 &&
                    s.ScanType == "Departure"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        // 2. Invalid scan type should be rejected.
        [Test]
        public void RecordScanAsync_InvalidScanType_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.RecordScanAsync(
                    1, 10, "Invalid"));

            _scanEventDao.Verify(x => x.RecordScanAsync(
                It.IsAny<ScanEvent>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        // 3. Delivered shipment should not accept another scan.
        [Test]
        public void RecordScanAsync_DeliveredShipment_ThrowsException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1,
                    Status = "Delivered"
                });

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _service.RecordScanAsync(
                    1, 10, "Departure"));

            _scanEventDao.Verify(x => x.RecordScanAsync(
                It.IsAny<ScanEvent>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        // 4. Shipment can be delivered only when OutForDelivery.
        [Test]
        public async Task MarkAsDeliveredAsync_ValidShipment_Succeeds()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1,
                    Status = "OutForDelivery"
                });

            _shipmentDao
                .Setup(x => x.MarkAsDeliveredAsync(
                    1,
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            Assert.DoesNotThrowAsync(
                async () => await _service.MarkAsDeliveredAsync(1));

            _shipmentDao.Verify(x => x.MarkAsDeliveredAsync(
                1,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
