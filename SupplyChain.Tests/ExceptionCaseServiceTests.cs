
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
    public class ExceptionCaseServiceTests
    {
        private Mock<IExceptionCaseDao> _exceptionDao = null!;
        private Mock<IShipmentDao> _shipmentDao = null!;
        private ExceptionCaseService _exceptionService = null!;

        [SetUp]
        public void Setup()
        {
            _exceptionDao = new Mock<IExceptionCaseDao>();
            _shipmentDao = new Mock<IShipmentDao>();

            _exceptionService = new ExceptionCaseService(
                _exceptionDao.Object,
                _shipmentDao.Object);
        }

        private Shipment GetValidShipment()
        {
            return new Shipment
            {
                ShipmentId = 1,
                TrackingNumber = "TRK001",
                Status = "InTransit"
            };
        }

        private ExceptionCase GetValidException()
        {
            return new ExceptionCase
            {
                ExceptionId = 1,
                ShipmentId = 1,
                ExceptionType = "Delay",
                Description = "Shipment delayed",
                Status = "Open"
            };
        }

        // OPEN EXCEPTION

        [Test]
        public async Task OpenException_ValidDetails_ReturnsId()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _exceptionDao
                .Setup(x => x.OpenIfNotExistsAsync(
                    It.IsAny<ExceptionCase>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _exceptionService.OpenExceptionAsync(
                1, "Delay", "Shipment delayed");

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void OpenException_InvalidShipmentId_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _exceptionService.OpenExceptionAsync(
                    0, "Delay", "Description"));
        }

        [Test]
        public void OpenException_EmptyType_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _exceptionService.OpenExceptionAsync(
                    1, "", "Description"));
        }

        [Test]
        public void OpenException_ShipmentNotFound_ThrowsInvalidOperationException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _exceptionService.OpenExceptionAsync(
                    1, "Delay", "Description"));
        }

        [Test]
        public async Task OpenException_ExistingOpenException_ReturnsDaoResult()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _exceptionDao
                .Setup(x => x.OpenIfNotExistsAsync(
                    It.IsAny<ExceptionCase>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(0);

            var result = await _exceptionService.OpenExceptionAsync(
                1, "Delay", "Description");

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public async Task OpenException_BlankDescription_StoresNullDescription()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _exceptionDao
                .Setup(x => x.OpenIfNotExistsAsync(
                    It.IsAny<ExceptionCase>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(2);

            var result = await _exceptionService.OpenExceptionAsync(
                1, " Delay ", "   ");

            Assert.That(result, Is.EqualTo(2));

            _exceptionDao.Verify(x => x.OpenIfNotExistsAsync(
                It.Is<ExceptionCase>(e =>
                    e.ExceptionType == "Delay" &&
                    e.Description == null),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        // GET EXCEPTION

        [Test]
        public async Task GetExceptionById_ExistingId_ReturnsException()
        {
            _exceptionDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidException());

            var result = await _exceptionService.GetExceptionByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.ExceptionId, Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void GetExceptionById_InvalidId_ThrowsArgumentException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _exceptionService.GetExceptionByIdAsync(id));
        }

        [Test]
        public async Task GetExceptionById_NotFound_ReturnsNull()
        {
            _exceptionDao
                .Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ExceptionCase?)null);

            var result = await _exceptionService.GetExceptionByIdAsync(99);

            Assert.That(result, Is.Null);
        }

        // GET EXCEPTIONS BY SHIPMENT

        [Test]
        public async Task GetExceptionsByShipment_ValidId_ReturnsExceptions()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidShipment());

            _exceptionDao
                .Setup(x => x.GetByShipmentIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ExceptionCase>
                {
                    GetValidException()
                });

            var result = await _exceptionService.GetExceptionsByShipmentAsync(1);

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetExceptionsByShipment_InvalidId_ThrowsArgumentException()
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _exceptionService.GetExceptionsByShipmentAsync(0));
        }

        [Test]
        public void GetExceptionsByShipment_ShipmentNotFound_ThrowsInvalidOperationException()
        {
            _shipmentDao
                .Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Shipment?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _exceptionService.GetExceptionsByShipmentAsync(99));
        }

        // RESOLVE EXCEPTION

        [Test]
        public async Task ResolveException_OpenCase_CompletesSuccessfully()
        {
            _exceptionDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidException());

            _exceptionDao
                .Setup(x => x.ResolveAsync(
                    1,
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            Assert.DoesNotThrowAsync(async () =>
                await _exceptionService.ResolveExceptionAsync(1));

            _exceptionDao.Verify(x => x.ResolveAsync(
                1,
                It.IsAny<DateTime>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void ResolveException_InvalidId_ThrowsArgumentException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(() =>
                _exceptionService.ResolveExceptionAsync(id));
        }

        [Test]
        public void ResolveException_NotFound_ThrowsInvalidOperationException()
        {
            _exceptionDao
                .Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((ExceptionCase?)null);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _exceptionService.ResolveExceptionAsync(99));
        }

        [Test]
        public void ResolveException_AlreadyResolved_ThrowsInvalidOperationException()
        {
            var exception = GetValidException();
            exception.Status = "Resolved";

            _exceptionDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(exception);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _exceptionService.ResolveExceptionAsync(1));
        }

        [Test]
        public void ResolveException_DaoReturnsFalse_ThrowsInvalidOperationException()
        {
            _exceptionDao
                .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidException());

            _exceptionDao
                .Setup(x => x.ResolveAsync(
                    1,
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            Assert.ThrowsAsync<InvalidOperationException>(() =>
                _exceptionService.ResolveExceptionAsync(1));
        }

        // OVERDUE SHIPMENT MONITOR

        [Test]
        public async Task CheckOverdueShipments_NoOverdue_ReturnsZero()
        {
            _shipmentDao
                .Setup(x => x.GetOverdueShipmentsAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Shipment>());

            var result = await _exceptionService.CheckOverdueShipmentsAsync();

            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public async Task CheckOverdueShipments_OverdueShipments_CreatesExceptions()
        {
            _shipmentDao
                .Setup(x => x.GetOverdueShipmentsAsync(
                    It.IsAny<DateTime>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Shipment>
                {
                    GetValidShipment(),
                    new Shipment
                    {
                        ShipmentId = 2,
                        TrackingNumber = "TRK002",
                        Status = "InTransit"
                    }
                });

            _exceptionDao
                .Setup(x => x.OpenIfNotExistsAsync(
                    It.IsAny<ExceptionCase>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _exceptionService.CheckOverdueShipmentsAsync();

            Assert.That(result, Is.EqualTo(2));

            _exceptionDao.Verify(x => x.OpenIfNotExistsAsync(
                It.IsAny<ExceptionCase>(),
                It.IsAny<CancellationToken>()), Times.Exactly(2));
        }
    }
}
