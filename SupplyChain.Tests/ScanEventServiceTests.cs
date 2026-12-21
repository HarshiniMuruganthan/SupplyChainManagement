
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SupplyChain.Tests
{
    [TestFixture]
    public class ScanEventServiceTests
    {
        private Mock<IScanEventDao> _scanDao = null!;
        private Mock<IShipmentDao> _shipmentDao = null!;
        private Mock<IHubDao> _hubDao = null!;
        private ScanEventService _scanService = null!;

        [SetUp]
        public void Setup()
        {
            _scanDao = new Mock<IScanEventDao>();
            _shipmentDao = new Mock<IShipmentDao>();
            _hubDao = new Mock<IHubDao>();

            _scanService = new ScanEventService(
                _scanDao.Object,
                _shipmentDao.Object,
                _hubDao.Object);
        }

        private Shipment GetValidShipment()
        {
            return new Shipment
            {
                ShipmentId = 1,
                TrackingNumber = "TRK001",
                OriginHubId = 1,
                DestinationHubId = 2,
                Status = "InTransit"
            };
        }

        private Hub GetValidHub(int id)
        {
            return new Hub
            {
                HubId = id,
                HubName = "Hub " + id,
                Location = "Coimbatore"
            };
        }

        // RECORD SCAN

        [Test]
        public async Task RecordScan_ValidDeparture_ReturnsScanId()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _scanDao
                .Setup(x => x.RecordScanAsync(
                    It.IsAny<ScanEvent>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _scanService.RecordScanAsync(
                1, 1, "Departure");

            Assert.That(result, Is.EqualTo(1));
        }

        [TestCase(0, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, 0)]
        [TestCase(1, -1)]
        public void RecordScan_InvalidIds_ThrowsArgumentException(
            int shipmentId, int hubId)
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _scanService.RecordScanAsync(
                    shipmentId, hubId, "Departure"));
        }

        [Test]
        public void RecordScan_InvalidScanType_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _scanService.RecordScanAsync(1, 1, "Invalid"));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("Unknown")]
        public void RecordScan_InvalidScanTypeValues_ThrowsArgumentException(
            string scanType)
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _scanService.RecordScanAsync(1, 1, scanType));
        }

        [Test]
        public void RecordScan_ShipmentNotFound_ThrowsInvalidOperationException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.RecordScanAsync(1, 1, "Departure"));
        }

        [Test]
        public void RecordScan_DeliveredShipment_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.Status = "Delivered";

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.RecordScanAsync(1, 1, "Departure"));
        }

        [Test]
        public void RecordScan_HubNotFound_ThrowsInvalidOperationException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Hub?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.RecordScanAsync(1, 1, "Departure"));
        }

        [Test]
        public async Task RecordScan_DaoReturnsZero_ReturnsZero()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _scanDao
                .Setup(x => x.RecordScanAsync(
                    It.IsAny<ScanEvent>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var result = await _scanService.RecordScanAsync(
                1, 1, "Departure");

            Assert.That(result, Is.EqualTo(0));
        }

        // GET SCAN HISTORY

        [Test]
        public async Task GetScanHistory_ValidShipment_ReturnsScans()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            var scans = new List<ScanEvent>
            {
                new ScanEvent(),
                new ScanEvent()
            };

            _scanDao
                .Setup(x => x.GetByShipmentIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(scans);

            var result = await _scanService.GetScanHistoryAsync(1);

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void GetScanHistory_InvalidShipmentId_ThrowsArgumentException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _scanService.GetScanHistoryAsync(id));
        }

        [Test]
        public void GetScanHistory_ShipmentNotFound_ThrowsInvalidOperationException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.GetScanHistoryAsync(99));
        }

        [Test]
        public async Task GetScanHistory_NoScans_ReturnsEmptyList()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _scanDao
                .Setup(x => x.GetByShipmentIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ScanEvent>());

            var result = await _scanService.GetScanHistoryAsync(1);

            Assert.That(result, Is.Empty);
        }

        // MARK SHIPMENT AS DELIVERED

        [Test]
        public async Task MarkAsDelivered_OutForDelivery_CompletesSuccessfully()
        {
            var shipment = GetValidShipment();
            shipment.Status = "OutForDelivery";

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            _shipmentDao
                .Setup(x => x.MarkAsDeliveredAsync(
                    1,
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            Assert.DoesNotThrowAsync(async () =>
                await _scanService.MarkAsDeliveredAsync(1));

            _shipmentDao.Verify(x => x.MarkAsDeliveredAsync(
                1,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void MarkAsDelivered_InvalidId_ThrowsArgumentException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _scanService.MarkAsDeliveredAsync(id));
        }

        [Test]
        public void MarkAsDelivered_ShipmentNotFound_ThrowsInvalidOperationException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.MarkAsDeliveredAsync(99));
        }

        [Test]
        public void MarkAsDelivered_WrongStatus_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.Status = "InTransit";

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.MarkAsDeliveredAsync(1));
        }

        [Test]
        public void MarkAsDelivered_DaoReturnsFalse_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.Status = "OutForDelivery";

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            _shipmentDao
                .Setup(x => x.MarkAsDeliveredAsync(
                    1,
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _scanService.MarkAsDeliveredAsync(1));
        }
    }
}
