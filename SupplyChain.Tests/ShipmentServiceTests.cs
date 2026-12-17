
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    public class ShipmentServiceTests
    {
        private Mock<IShipmentDao> _shipmentDao = null!;
        private Mock<IOrderDao> _orderDao = null!;
        private Mock<ICarrierDao> _carrierDao = null!;
        private Mock<IHubDao> _hubDao = null!;

        private ShipmentService _service = null!;

        [SetUp]
        public void Setup()
        {
            _shipmentDao = new Mock<IShipmentDao>();
            _orderDao = new Mock<IOrderDao>();
            _carrierDao = new Mock<ICarrierDao>();
            _hubDao = new Mock<IHubDao>();

            _service = new ShipmentService(
                _shipmentDao.Object,
                _orderDao.Object,
                _carrierDao.Object,
                _hubDao.Object);
        }

        private void SetupHubs()
        {
            _hubDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Hub { HubId = 1 });

            _hubDao.Setup(x => x.GetByIdAsync(
                2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Hub { HubId = 2 });
        }

        [Test]
        public async Task CreateShipmentAsync_ValidData_ReturnsShipmentId()
        {
            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Carrier
                {
                    CarrierId = 1,
                    FragileCertified = true
                });

            SetupHubs();

            _orderDao.Setup(x => x.GetByIdAsync(
                10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Order
                {
                    OrderId = 10,
                    IsFragile = false
                });

            _shipmentDao.Setup(x => x.CreateShipmentAsync(
                It.IsAny<Shipment>(),
                It.IsAny<IReadOnlyList<int>>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(501);

            Shipment shipment = new Shipment
            {
                TrackingNumber = "TEST501",
                CarrierId = 1,
                OriginHubId = 1,
                DestinationHubId = 2,
                ETA = DateTime.Now.AddDays(2)
            };

            int result = await _service.CreateShipmentAsync(
                shipment, new List<int> { 10 });

            Assert.That(result, Is.EqualTo(501));
            Assert.That(shipment.Status, Is.EqualTo("Created"));
            Assert.That(shipment.CreatedAt, Is.Not.EqualTo(default(DateTime)));
        }

        [Test]
        public void CreateShipmentAsync_SameHubs_ThrowsException()
        {
            Shipment shipment = new Shipment
            {
                TrackingNumber = "TEST502",
                CarrierId = 1,
                OriginHubId = 1,
                DestinationHubId = 1,
                ETA = DateTime.Now.AddDays(2)
            };

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.CreateShipmentAsync(
                    shipment, new List<int> { 10 }));
        }

        [Test]
        public void CreateShipmentAsync_FragileOrderWithUncertifiedCarrier_ThrowsException()
        {
            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Carrier
                {
                    CarrierId = 1,
                    FragileCertified = false
                });

            SetupHubs();

            _orderDao.Setup(x => x.GetByIdAsync(
                10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Order
                {
                    OrderId = 10,
                    IsFragile = true
                });

            Shipment shipment = new Shipment
            {
                TrackingNumber = "TEST503",
                CarrierId = 1,
                OriginHubId = 1,
                DestinationHubId = 2,
                ETA = DateTime.Now.AddDays(2)
            };

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _service.CreateShipmentAsync(
                    shipment, new List<int> { 10 }));

            _shipmentDao.Verify(x => x.CreateShipmentAsync(
                It.IsAny<Shipment>(),
                It.IsAny<IReadOnlyList<int>>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void UpdateShipmentAsync_DeliveredShipment_ThrowsException()
        {
            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1,
                    Status = "Delivered"
                });

            Shipment shipment = new Shipment
            {
                ShipmentId = 1,
                TrackingNumber = "TEST501",
                CarrierId = 1,
                OriginHubId = 1,
                DestinationHubId = 2
            };

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _service.UpdateShipmentAsync(shipment));

            _shipmentDao.Verify(x => x.UpdateAsync(
                It.IsAny<Shipment>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void UpdateShipmentAsync_FragileOrderWithUncertifiedCarrier_ThrowsException()
        {
            Shipment shipment = new Shipment
            {
                ShipmentId = 1,
                TrackingNumber = "TRK100",
                CarrierId = 2,
                OriginHubId = 1,
                DestinationHubId = 2
            };

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1,
                    CarrierId = 1,
                    OriginHubId = 1,
                    DestinationHubId = 2,
                    CreatedAt = DateTime.Now,
                    Status = "Created"
                });

            _carrierDao.Setup(x => x.GetByIdAsync(
                2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Carrier
                {
                    CarrierId = 2,
                    FragileCertified = false
                });

            SetupHubs();

            _shipmentDao.Setup(x => x.GetOrderIdsByShipmentIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int> { 101 });

            _orderDao.Setup(x => x.GetByIdAsync(
                101, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Order
                {
                    OrderId = 101,
                    IsFragile = true
                });

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _service.UpdateShipmentAsync(shipment));

            _shipmentDao.Verify(x => x.UpdateAsync(
                It.IsAny<Shipment>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task UpdateShipmentAsync_FragileOrderWithCertifiedCarrier_Succeeds()
        {
            DateTime originalCreatedAt = DateTime.Now.AddDays(-2);

            Shipment shipment = new Shipment
            {
                ShipmentId = 1,
                TrackingNumber = "TRK100",
                CarrierId = 2,
                OriginHubId = 1,
                DestinationHubId = 2
            };

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Shipment
                {
                    ShipmentId = 1,
                    CarrierId = 1,
                    OriginHubId = 1,
                    DestinationHubId = 2,
                    CreatedAt = originalCreatedAt,
                    Status = "Created"
                });

            _carrierDao.Setup(x => x.GetByIdAsync(
                2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Carrier
                {
                    CarrierId = 2,
                    FragileCertified = true
                });

            SetupHubs();

            _shipmentDao.Setup(x => x.GetOrderIdsByShipmentIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int> { 101 });

            _orderDao.Setup(x => x.GetByIdAsync(
                101, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Order
                {
                    OrderId = 101,
                    IsFragile = true
                });

            _shipmentDao.Setup(x => x.UpdateAsync(
                It.IsAny<Shipment>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            bool result = await _service.UpdateShipmentAsync(shipment);

            Assert.That(result, Is.True);
            Assert.That(shipment.CreatedAt, Is.EqualTo(originalCreatedAt));

            _shipmentDao.Verify(x => x.UpdateAsync(
                It.IsAny<Shipment>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
