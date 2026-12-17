
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Services;
using SupplyChain.Entity;

namespace SupplyChain.Tests
{
    public class OrderServiceTests
    {
        private OrderService _orderService = null!;

        private Mock<IOrderDao> _orderDao = null!;
        private Mock<ICustomerDao> _customerDao = null!;

        [SetUp]
        public void Setup()
        {
            _orderDao = new Mock<IOrderDao>();
            _customerDao = new Mock<ICustomerDao>();

            _orderService = new OrderService(
                _orderDao.Object,
                _customerDao.Object);
        }

        [TestCase(0.5, 50)]
        [TestCase(2, 100)]
        [TestCase(6, 200)]
        [TestCase(12, 300)]
        public void CalculateFreight_ValidWeight_ReturnsCorrectCharge(
            decimal weight, decimal expectedCharge)
        {
            decimal actualCharge =
                _orderService.CalculateFreight(weight);

            Assert.That(actualCharge, Is.EqualTo(expectedCharge));
        }

        [Test]
        public void CalculateFreight_InvalidWeight_ThrowsException()
        {
            Assert.Throws<ArgumentException>(
                () => _orderService.CalculateFreight(0));
        }

        [Test]
        public async Task AddOrderAsync_ValidOrder_ReturnsOrderId()
        {
            _customerDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Customer
                {
                    CustomerId = 1,
                    CustomerName = "Test Customer"
                });

            _orderDao
                .Setup(x => x.AddAsync(
                    It.IsAny<Order>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(101);

            Order order = new Order
            {
                CustomerId = 1,
                Weight = 3,
                IsFragile = false
            };

            int orderId = await _orderService.AddOrderAsync(order);

            Assert.That(orderId, Is.EqualTo(101));
            Assert.That(order.FreightCharge, Is.EqualTo(100m));
            Assert.That(order.OrderDate, Is.Not.EqualTo(default(DateTime)));

            _orderDao.Verify(x => x.AddAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void AddOrderAsync_CustomerNotFound_ThrowsException()
        {
            _customerDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Customer?)null);

            Order order = new Order
            {
                CustomerId = 1,
                Weight = 3
            };

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _orderService.AddOrderAsync(order));

            _orderDao.Verify(x => x.AddAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public void AddOrderAsync_InvalidWeight_ThrowsException()
        {
            Order order = new Order
            {
                CustomerId = 1,
                Weight = 0
            };

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _orderService.AddOrderAsync(order));

            _customerDao.Verify(x => x.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
