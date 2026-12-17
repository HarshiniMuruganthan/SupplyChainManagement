
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    public class HubServiceTests
    {
        private Mock<IHubDao> _hubDao = null!;
        private HubService _service = null!;

        [SetUp]
        public void Setup()
        {
            _hubDao = new Mock<IHubDao>();
            _service = new HubService(_hubDao.Object);
        }

        private Hub CreateValidHub()
        {
            return new Hub
            {
                HubName = "Chennai Hub",
                Location = "Chennai"
            };
        }

        // 1. Valid hub should be added.
        [Test]
        public async Task AddHubAsync_ValidHub_Succeeds()
        {
            Hub hub = CreateValidHub();

            _hubDao
                .Setup(x => x.AddAsync(
                    hub, It.IsAny<CancellationToken>()))
                .ReturnsAsync(101);

            int result = await _service.AddHubAsync(hub);

            Assert.That(result, Is.EqualTo(101));

            _hubDao.Verify(x => x.AddAsync(
                hub, It.IsAny<CancellationToken>()), Times.Once);
        }

        // 2. Missing hub location should be rejected.
        [Test]
        public void AddHubAsync_EmptyLocation_ThrowsException()
        {
            Hub hub = CreateValidHub();
            hub.Location = "";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddHubAsync(hub));

            _hubDao.Verify(x => x.AddAsync(
                It.IsAny<Hub>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
