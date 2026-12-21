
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

        private Shipment GetValidShipment()
        {
            return new Shipment
            {
                TrackingNumber = "TRK001",
                CarrierId = 1,
                OriginHubId = 1,
                DestinationHubId = 2,
                ETA= DateTime.Now.AddDays(3),
                Status = "Created"
            };
        }

        private Carrier GetValidCarrier()
        {
            return new Carrier
            {
                CarrierId = 1,
                CarrierName = "ABC Logistics",
                FragileCertified = true
            };
        }

        private Hub GetValidHub(int id)
        {
            return new Hub
            {
                HubId = id,
                HubName = "Hub " + id,
                Location = "Location " + id
            };
        }

        private Order GetValidOrder(int id)
        {
            return new Order
            {
                OrderId = id,
                CustomerId = 1,
                Weight = 2,
                IsFragile = false
            };
        }

        private void SetupValidReferences()
        {
            _carrierDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCarrier());

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _hubDao
                .Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(2));

            _orderDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidOrder(1));
        }

        // CREATE SHIPMENT TESTS

        [Test]
        public async Task CreateShipmentAsync_ValidShipment_ReturnsShipmentId()
        {
            SetupValidReferences();

            _shipmentDao
                .Setup(x => x.CreateShipmentAsync(
                    It.IsAny<Shipment>(),
                    It.IsAny<IReadOnlyList<int>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _service.CreateShipmentAsync(
                GetValidShipment(),
                new List<int> { 1 });

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void CreateShipmentAsync_NullShipment_ThrowsArgumentNullException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(() =>
                _service.CreateShipmentAsync(null!, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_EmptyTrackingNumber_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.TrackingNumber = "";

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(shipment, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_InvalidCarrierId_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.CarrierId = 0;

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(shipment, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_SameOriginAndDestination_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.DestinationHubId = shipment.OriginHubId;

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(shipment, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_PastETA_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.ETA = DateTime.Now.AddDays(-1);

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(shipment, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_EmptyOrderList_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int>()));
        }

        [Test]
        public void CreateShipmentAsync_NullOrderList_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    null!));
        }

        [Test]
        public void CreateShipmentAsync_DuplicateOrderIds_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int> { 1, 1 }));
        }

        [Test]
        public void CreateShipmentAsync_InvalidOrderId_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int> { 0 }));
        }

        [Test]
        public void CreateShipmentAsync_CarrierNotFound_ThrowsInvalidOperationException()
        {
            _carrierDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Carrier?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_OriginHubNotFound_ThrowsInvalidOperationException()
        {
            _carrierDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCarrier());

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Hub?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_OrderNotFound_ThrowsInvalidOperationException()
        {
            SetupValidReferences();

            _orderDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Order?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_FragileOrderWithUncertifiedCarrier_ThrowsInvalidOperationException()
        {
            var carrier = GetValidCarrier();
            carrier.FragileCertified = false;

            _carrierDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(carrier);

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _hubDao
                .Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(2));

            var order = GetValidOrder(1);
            order.IsFragile = true;

            _orderDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(order);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(),
                    new List<int> { 1 }));
        }

        // GET SHIPMENT TESTS

        [Test]
        public async Task GetShipmentByIdAsync_ExistingShipment_ReturnsShipment()
        {
            var shipment = GetValidShipment();

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            var result = await _service.GetShipmentByIdAsync(1);

            Assert.That(result, Is.SameAs(shipment));
        }

        [Test]
        public void GetShipmentByIdAsync_InvalidId_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.GetShipmentByIdAsync(0));
        }

        [Test]
        public async Task GetShipmentByIdAsync_NotFound_ReturnsNull()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(10, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            var result = await _service.GetShipmentByIdAsync(10);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetShipmentByTrackingNumberAsync_ExistingShipment_ReturnsShipment()
        {
            var shipment = GetValidShipment();

            _shipmentDao
                .Setup(x => x.GetByTrackingNumberAsync(
                    "TRK001",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            var result = await _service.GetShipmentByTrackingNumberAsync("TRK001");

            Assert.That(result, Is.SameAs(shipment));
        }

        [Test]
        public async Task GetAllShipmentsAsync_ReturnsAllShipments()
        {
            IReadOnlyList<Shipment> shipments =
                new List<Shipment>
                {
                    GetValidShipment(),
                    GetValidShipment()
                };

            _shipmentDao
                .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipments);

            var result = await _service.GetAllShipmentsAsync();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        // UPDATE SHIPMENT TESTS

        [Test]
        public void UpdateShipmentAsync_NullShipment_ThrowsArgumentNullException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(() =>
                _service.UpdateShipmentAsync(null!));
        }

        [Test]
        public void UpdateShipmentAsync_DeliveredShipment_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;
            shipment.Status = "Delivered";

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(shipment);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public async Task UpdateShipmentAsync_ShipmentNotFound_ReturnsFalse()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            var result = await _service.UpdateShipmentAsync(shipment);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task UpdateShipmentAsync_ValidShipment_ReturnsTrue()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            var existingShipment = GetValidShipment();
            existingShipment.ShipmentId = 1;
            existingShipment.CreatedAt = DateTime.Now.AddDays(-2);

            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingShipment);

            SetupValidReferences();

            _shipmentDao
                .Setup(x => x.GetOrderIdsByShipmentIdAsync(
                    1,
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int> { 1 });

            _shipmentDao
                .Setup(x => x.UpdateAsync(
                    It.IsAny<Shipment>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateShipmentAsync(shipment);

            Assert.That(result, Is.True);
            Assert.That(shipment.CreatedAt, Is.EqualTo(existingShipment.CreatedAt));
        }

        [TestCase(0, 2)]
        [TestCase(1, 0)]
        public void CreateShipmentAsync_InvalidHubId_ThrowsArgumentException(
            int originHubId, int destinationHubId)
        {
            var shipment = GetValidShipment();
            shipment.OriginHubId = originHubId;
            shipment.DestinationHubId = destinationHubId;

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(shipment, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_WhitespaceTrackingNumber_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.TrackingNumber = "   ";

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateShipmentAsync(shipment, new List<int> { 1 }));
        }

        [Test]
        public void CreateShipmentAsync_DestinationHubNotFound_ThrowsInvalidOperationException()
        {
            _carrierDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCarrier());

            _hubDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _hubDao
                .Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Hub?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateShipmentAsync(
                    GetValidShipment(), new List<int> { 1 }));
        }

        [Test]
        public async Task CreateShipmentAsync_FragileOrderWithCertifiedCarrier_Succeeds()
        {
            SetupValidReferences();

            var order = GetValidOrder(1);
            order.IsFragile = true;

            _orderDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(order);

            _shipmentDao
                .Setup(x => x.CreateShipmentAsync(
                    It.IsAny<Shipment>(),
                    It.IsAny<IReadOnlyList<int>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(5);

            var result = await _service.CreateShipmentAsync(
                GetValidShipment(), new List<int> { 1 });

            Assert.That(result, Is.EqualTo(5));
        }
        [Test]
        public void GetShipmentByTrackingNumberAsync_WhitespaceTrackingNumber_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.GetShipmentByTrackingNumberAsync("   "));
        }

        [Test]
        public async Task GetShipmentByTrackingNumberAsync_TrimsTrackingNumber()
        {
            _shipmentDao.Setup(x => x.GetByTrackingNumberAsync(
                "TRK001", It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            var result = await _service.GetShipmentByTrackingNumberAsync(" TRK001 ");

            Assert.That(result, Is.Not.Null);
            _shipmentDao.Verify(x => x.GetByTrackingNumberAsync(
                "TRK001", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void UpdateShipmentAsync_InvalidShipmentId_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 0;

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public void UpdateShipmentAsync_WhitespaceTrackingNumber_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;
            shipment.TrackingNumber = "   ";

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }
        [TestCase(0, 2)]
        [TestCase(1, 0)]
        public void UpdateShipmentAsync_InvalidHubId_ThrowsArgumentException(
    int originHubId, int destinationHubId)
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;
            shipment.OriginHubId = originHubId;
            shipment.DestinationHubId = destinationHubId;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public void UpdateShipmentAsync_SameOriginAndDestination_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;
            shipment.DestinationHubId = shipment.OriginHubId;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public void UpdateShipmentAsync_InvalidCarrierId_ThrowsArgumentException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;
            shipment.CarrierId = 0;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            Assert.ThrowsAsync<ArgumentException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }
        [Test]
        public void UpdateShipmentAsync_CarrierNotFound_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Carrier?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public void UpdateShipmentAsync_OriginHubNotFound_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCarrier());

            _hubDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Hub?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public void UpdateShipmentAsync_DestinationHubNotFound_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCarrier());

            _hubDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _hubDao.Setup(x => x.GetByIdAsync(
                2, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Hub?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }
        [Test]
        public void UpdateShipmentAsync_OrderNotFound_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCarrier());

            _hubDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _hubDao.Setup(x => x.GetByIdAsync(
                2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(2));

            _shipmentDao.Setup(x => x.GetOrderIdsByShipmentIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int> { 10 });

            _orderDao.Setup(x => x.GetByIdAsync(
                10, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Order?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }

        [Test]
        public void UpdateShipmentAsync_FragileOrderWithUncertifiedCarrier_ThrowsInvalidOperationException()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            var carrier = GetValidCarrier();
            carrier.FragileCertified = false;

            var order = GetValidOrder(10);
            order.IsFragile = true;

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(carrier);

            _hubDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(1));

            _hubDao.Setup(x => x.GetByIdAsync(
                2, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidHub(2));

            _shipmentDao.Setup(x => x.GetOrderIdsByShipmentIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int> { 10 });

            _orderDao.Setup(x => x.GetByIdAsync(
                10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(order);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.UpdateShipmentAsync(shipment));
        }
        [Test]
        public async Task UpdateShipmentAsync_NonFragileOrder_Succeeds()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            var existingShipment = GetValidShipment();
            existingShipment.ShipmentId = 1;
            existingShipment.CreatedAt = DateTime.Now.AddDays(-2);

            SetupValidReferences();

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingShipment);

            _shipmentDao.Setup(x => x.GetOrderIdsByShipmentIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int> { 10 });

            _orderDao.Setup(x => x.GetByIdAsync(
                10, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidOrder(10));

            _shipmentDao.Setup(x => x.UpdateAsync(
                It.IsAny<Shipment>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateShipmentAsync(shipment);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task UpdateShipmentAsync_DaoReturnsFalse_ReturnsFalse()
        {
            var shipment = GetValidShipment();
            shipment.ShipmentId = 1;

            var existingShipment = GetValidShipment();
            existingShipment.ShipmentId = 1;

            SetupValidReferences();

            _shipmentDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingShipment);

            _shipmentDao.Setup(x => x.GetOrderIdsByShipmentIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<int>());

            _shipmentDao.Setup(x => x.UpdateAsync(
                It.IsAny<Shipment>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _service.UpdateShipmentAsync(shipment);

            Assert.That(result, Is.False);
        }
    }
}
