
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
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

        private Carrier CreateValidCarrier()
        {
            return new Carrier
            {
                CarrierName = "BlueDart Logistics",
                ContactNumber = "9876543210",
                FragileCertified = true
            };
        }

        // 1. Valid carrier should be added.
        [Test]
        public async Task AddCarrierAsync_ValidCarrier_Succeeds()
        {
            Carrier carrier = CreateValidCarrier();

            _carrierDao
                .Setup(x => x.AddAsync(
                    carrier, It.IsAny<CancellationToken>()))
                .ReturnsAsync(101);

            int result = await _service.AddCarrierAsync(carrier);

            Assert.That(result, Is.EqualTo(101));

            _carrierDao.Verify(x => x.AddAsync(
                carrier, It.IsAny<CancellationToken>()), Times.Once);
        }

        // 2. Contact number exceeding 15 characters should be rejected.
        [Test]
        public void AddCarrierAsync_InvalidContact_ThrowsException()
        {
            Carrier carrier = CreateValidCarrier();
            carrier.ContactNumber = "1234567890123456";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCarrierAsync(carrier));

            _carrierDao.Verify(x => x.AddAsync(
                It.IsAny<Carrier>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        // 3. Carrier certification should be retrievable.
        [Test]
        public async Task GetCarrierByIdAsync_ReturnsCarrierCertification()
        {
            Carrier carrier = CreateValidCarrier();
            carrier.CarrierId = 1;

            _carrierDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(carrier);

            Carrier? result = await _service.GetCarrierByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.FragileCertified, Is.True);
        }
    }
}
