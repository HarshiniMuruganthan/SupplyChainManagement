
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    [TestFixture]
    public class CarrierServiceTests
    {
        private Mock<ICarrierDao> _carrierDao = null!;
        private CarrierService _service = null!;

        [SetUp]
        public void Setup()
        {
            _carrierDao = new Mock<ICarrierDao>();
            _service = new CarrierService(_carrierDao.Object);
        }

        private Carrier GetValidCarrier()
        {
            return new Carrier
            {
                CarrierId = 1,
                CarrierName = "Fast Express",
                ContactNumber = "9876543210",
                FragileCertified = true
            };
        }

        // ADD CARRIER TESTS

        [Test]
        public async Task AddCarrier_ValidCarrier_ReturnsId()
        {
            Carrier carrier = GetValidCarrier();

            _carrierDao.Setup(x => x.AddAsync(
                carrier, It.IsAny<CancellationToken>()))
                .ReturnsAsync(10);

            int result = await _service.AddCarrierAsync(carrier);

            Assert.That(result, Is.EqualTo(10));
        }

        [Test]
        public void AddCarrier_NullCarrier_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.AddCarrierAsync(null!));

            _carrierDao.Verify(x => x.AddAsync(
                It.IsAny<Carrier>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void AddCarrier_InvalidName_ThrowsException(string? name)
        {
            Carrier carrier = GetValidCarrier();
            carrier.CarrierName = name!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCarrierAsync(carrier));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void AddCarrier_InvalidContact_ThrowsException(string? contact)
        {
            Carrier carrier = GetValidCarrier();
            carrier.ContactNumber = contact!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCarrierAsync(carrier));
        }

        [Test]
        public void AddCarrier_ContactExceeds15Characters_ThrowsException()
        {
            Carrier carrier = GetValidCarrier();
            carrier.ContactNumber = "1234567890123456";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCarrierAsync(carrier));
        }

        [Test]
        public async Task AddCarrier_ContactExactly15Characters_Succeeds()
        {
            Carrier carrier = GetValidCarrier();
            carrier.ContactNumber = "123456789012345";

            _carrierDao.Setup(x => x.AddAsync(
                carrier, It.IsAny<CancellationToken>()))
                .ReturnsAsync(5);

            int result = await _service.AddCarrierAsync(carrier);

            Assert.That(result, Is.EqualTo(5));
        }

        // GET BY ID TESTS

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-100)]
        public void GetCarrierById_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.GetCarrierByIdAsync(id));
        }

        [Test]
        public async Task GetCarrierById_ExistingCarrier_ReturnsCarrier()
        {
            Carrier carrier = GetValidCarrier();

            _carrierDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(carrier);

            Carrier? result = await _service.GetCarrierByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.CarrierName, Is.EqualTo("Fast Express"));
        }

        [Test]
        public async Task GetCarrierById_NonExistingCarrier_ReturnsNull()
        {
            _carrierDao.Setup(x => x.GetByIdAsync(
                99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Carrier?)null);

            Carrier? result = await _service.GetCarrierByIdAsync(99);

            Assert.That(result, Is.Null);
        }

        // GET ALL TESTS

        [Test]
        public async Task GetAllCarriers_ReturnsCarriers()
        {
            List<Carrier> carriers = new()
            {
                GetValidCarrier(),
                new Carrier
                {
                    CarrierId = 2,
                    CarrierName = "Safe Transport",
                    ContactNumber = "9876543211",
                    FragileCertified = false
                }
            };

            _carrierDao.Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(carriers);

            var result = await _service.GetAllCarriersAsync();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllCarriers_EmptyDatabase_ReturnsEmptyList()
        {
            _carrierDao.Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Carrier>());

            var result = await _service.GetAllCarriersAsync();

            Assert.That(result, Is.Empty);
        }

        // UPDATE TESTS

        [Test]
        public void UpdateCarrier_NullCarrier_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.UpdateCarrierAsync(null!));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void UpdateCarrier_InvalidId_ThrowsException(int id)
        {
            Carrier carrier = GetValidCarrier();
            carrier.CarrierId = id;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCarrierAsync(carrier));
        }

        [Test]
        public async Task UpdateCarrier_ValidCarrier_ReturnsTrue()
        {
            Carrier carrier = GetValidCarrier();

            _carrierDao.Setup(x => x.UpdateAsync(
                carrier, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            bool result = await _service.UpdateCarrierAsync(carrier);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task UpdateCarrier_DaoReturnsFalse_ReturnsFalse()
        {
            Carrier carrier = GetValidCarrier();

            _carrierDao.Setup(x => x.UpdateAsync(
                carrier, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            bool result = await _service.UpdateCarrierAsync(carrier);

            Assert.That(result, Is.False);
        }

        [Test]
        public void UpdateCarrier_InvalidName_ThrowsException()
        {
            Carrier carrier = GetValidCarrier();
            carrier.CarrierName = "";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCarrierAsync(carrier));
        }

        [Test]
        public void UpdateCarrier_InvalidContact_ThrowsException()
        {
            Carrier carrier = GetValidCarrier();
            carrier.ContactNumber = "1234567890123456";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCarrierAsync(carrier));
        }

        // DELETE TESTS

        [TestCase(0)]
        [TestCase(-1)]
        public void DeleteCarrier_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.DeleteCarrierAsync(id));
        }

        [Test]
        public async Task DeleteCarrier_ExistingCarrier_ReturnsTrue()
        {
            _carrierDao.Setup(x => x.DeleteAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            bool result = await _service.DeleteCarrierAsync(1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task DeleteCarrier_NonExistingCarrier_ReturnsFalse()
        {
            _carrierDao.Setup(x => x.DeleteAsync(
                99, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            bool result = await _service.DeleteCarrierAsync(99);

            Assert.That(result, Is.False);
        }
    }
}
