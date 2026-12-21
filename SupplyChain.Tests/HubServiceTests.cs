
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

        private Hub GetValidHub()
        {
            return new Hub
            {
                HubName = "Coimbatore Hub",
                Location = "Coimbatore"
            };
        }

        // ADD HUB

        [Test]
        public async Task AddHub_ValidHub_ReturnsId()
        {
            var hub = GetValidHub();

            _hubDao.Setup(x => x.AddAsync(
                hub, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _service.AddHubAsync(hub);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void AddHub_NullHub_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.AddHubAsync(null!));
        }

        [Test]
        public void AddHub_NullName_ThrowsException()
        {
            var hub = GetValidHub();
            hub.HubName = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddHubAsync(hub));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void AddHub_InvalidName_ThrowsException(string name)
        {
            var hub = GetValidHub();
            hub.HubName = name;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddHubAsync(hub));
        }

        [Test]
        public void AddHub_NullLocation_ThrowsException()
        {
            var hub = GetValidHub();
            hub.Location = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddHubAsync(hub));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void AddHub_InvalidLocation_ThrowsException(string location)
        {
            var hub = GetValidHub();
            hub.Location = location;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddHubAsync(hub));
        }

        // GET HUB

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-100)]
        public void GetHub_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.GetHubByIdAsync(id));
        }

        [Test]
        public async Task GetHub_ExistingId_ReturnsHub()
        {
            var hub = GetValidHub();
            hub.HubId = 1;

            _hubDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(hub);

            var result = await _service.GetHubByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.HubId, Is.EqualTo(1));
        }

        [Test]
        public async Task GetHub_NonExistingId_ReturnsNull()
        {
            _hubDao.Setup(x => x.GetByIdAsync(
                99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Hub?)null);

            var result = await _service.GetHubByIdAsync(99);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetAllHubs_ReturnsHubList()
        {
            IReadOnlyList<Hub> hubs = new List<Hub>
            {
                GetValidHub(),
                GetValidHub()
            };

            _hubDao.Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(hubs);

            var result = await _service.GetAllHubsAsync();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllHubs_EmptyList_ReturnsEmptyList()
        {
            _hubDao.Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Hub>());

            var result = await _service.GetAllHubsAsync();

            Assert.That(result, Is.Empty);
        }

        // UPDATE HUB

        [Test]
        public void UpdateHub_NullHub_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.UpdateHubAsync(null!));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void UpdateHub_InvalidId_ThrowsException(int id)
        {
            var hub = GetValidHub();
            hub.HubId = id;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateHubAsync(hub));
        }

        [Test]
        public async Task UpdateHub_ValidHub_ReturnsTrue()
        {
            var hub = GetValidHub();
            hub.HubId = 1;

            _hubDao.Setup(x => x.UpdateAsync(
                hub, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateHubAsync(hub);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task UpdateHub_NonExistingHub_ReturnsFalse()
        {
            var hub = GetValidHub();
            hub.HubId = 99;

            _hubDao.Setup(x => x.UpdateAsync(
                hub, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _service.UpdateHubAsync(hub);

            Assert.That(result, Is.False);
        }

        [Test]
        public void UpdateHub_InvalidName_ThrowsException()
        {
            var hub = GetValidHub();
            hub.HubId = 1;
            hub.HubName = " ";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateHubAsync(hub));
        }

        [Test]
        public void UpdateHub_InvalidLocation_ThrowsException()
        {
            var hub = GetValidHub();
            hub.HubId = 1;
            hub.Location = " ";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateHubAsync(hub));
        }

        // DELETE HUB

        [TestCase(0)]
        [TestCase(-1)]
        public void DeleteHub_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.DeleteHubAsync(id));
        }

        [Test]
        public async Task DeleteHub_ExistingHub_ReturnsTrue()
        {
            _hubDao.Setup(x => x.DeleteAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _service.DeleteHubAsync(1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task DeleteHub_NonExistingHub_ReturnsFalse()
        {
            _hubDao.Setup(x => x.DeleteAsync(
                99, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _service.DeleteHubAsync(99);

            Assert.That(result, Is.False);
        }
    }
}
