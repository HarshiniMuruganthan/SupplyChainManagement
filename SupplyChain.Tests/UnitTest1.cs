
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    [TestFixture]
    public class OrderServiceTests
    {
        private Mock<IOrderDao> _orderDao = null!;
        private Mock<ICustomerDao> _customerDao = null!;
        private OrderService _orderService = null!;

        [SetUp]
        public void Setup()
        {
            _orderDao = new Mock<IOrderDao>();
            _customerDao = new Mock<ICustomerDao>();

            _orderService = new OrderService(
                _orderDao.Object,
                _customerDao.Object);
        }

        private Customer GetValidCustomer()
        {
            return new Customer
            {
                CustomerId = 1,
                CustomerName = "Harshini",
                Phone = "9876543210",
                Email = "harshini@gmail.com",
                Address = "Coimbatore"
            };
        }

        private Order GetValidOrder()
        {
            return new Order
            {
                CustomerId = 1,
                Weight = 2
            };
        }

        // FREIGHT CALCULATION

        [TestCase(0.5, 50)]
        [TestCase(1, 50)]
        [TestCase(1.1, 100)]
        [TestCase(5, 100)]
        [TestCase(5.1, 200)]
        [TestCase(10, 200)]
        [TestCase(10.1, 300)]
        [TestCase(100, 300)]
        public void CalculateFreight_ValidWeight_ReturnsCorrectAmount(
            double weight, decimal expected)
        {
            var result = _orderService.CalculateFreight((decimal)weight);

            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-10)]
        public void CalculateFreight_InvalidWeight_ThrowsException(
            decimal weight)
        {
            Assert.Throws<System.ArgumentException>(
                () => _orderService.CalculateFreight(weight));
        }

        // ADD ORDER

        [Test]
        public async Task AddOrder_ValidOrder_ReturnsId()
        {
            var order = GetValidOrder();

            _customerDao.Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCustomer());

            _orderDao.Setup(x => x.AddAsync(
                    It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _orderService.AddOrderAsync(order);

            Assert.That(result, Is.EqualTo(1));
            Assert.That(order.FreightCharge, Is.EqualTo(100));
            Assert.That(order.OrderDate, Is.Not.EqualTo(default(DateTime)));
        }

        [Test]
        public void AddOrder_NullOrder_ThrowsException()
        {
            Assert.ThrowsAsync<System.ArgumentNullException>(
                async () => await _orderService.AddOrderAsync(null!));
        }

        [Test]
        public void AddOrder_InvalidCustomerId_ThrowsException()
        {
            var order = GetValidOrder();
            order.CustomerId = 0;

            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.AddOrderAsync(order));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void AddOrder_InvalidWeight_ThrowsException(decimal weight)
        {
            var order = GetValidOrder();
            order.Weight = weight;

            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.AddOrderAsync(order));
        }

        [Test]
        public void AddOrder_CustomerNotFound_ThrowsException()
        {
            var order = GetValidOrder();

            _customerDao.Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Customer?)null);

            Assert.ThrowsAsync<System.InvalidOperationException>(
                async () => await _orderService.AddOrderAsync(order));
        }

        // GET ORDER

        [TestCase(0)]
        [TestCase(-1)]
        public void GetOrder_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.GetOrderByIdAsync(id));
        }

        [Test]
        public async Task GetOrder_ExistingId_ReturnsOrder()
        {
            var order = GetValidOrder();
            order.OrderId = 1;

            _orderDao.Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(order);

            var result = await _orderService.GetOrderByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.OrderId, Is.EqualTo(1));
        }

        [Test]
        public async Task GetOrder_NotFound_ReturnsNull()
        {
            _orderDao.Setup(x => x.GetByIdAsync(
                    99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Order?)null);

            var result = await _orderService.GetOrderByIdAsync(99);

            Assert.That(result, Is.Null);
        }

        // UPDATE ORDER

        [Test]
        public async Task UpdateOrder_ValidOrder_ReturnsTrue()
        {
            var order = GetValidOrder();
            order.OrderId = 1;

            _customerDao.Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCustomer());

            _orderDao.Setup(x => x.UpdateAsync(
                    It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _orderService.UpdateOrderAsync(order);

            Assert.That(result, Is.True);
            Assert.That(order.FreightCharge, Is.EqualTo(100));
        }

        [Test]
        public void UpdateOrder_NullOrder_ThrowsException()
        {
            Assert.ThrowsAsync<System.ArgumentNullException>(
                async () => await _orderService.UpdateOrderAsync(null!));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void UpdateOrder_InvalidOrderId_ThrowsException(int id)
        {
            var order = GetValidOrder();
            order.OrderId = id;

            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.UpdateOrderAsync(order));
        }

        [Test]
        public void UpdateOrder_InvalidCustomerId_ThrowsException()
        {
            var order = GetValidOrder();
            order.OrderId = 1;
            order.CustomerId = 0;

            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.UpdateOrderAsync(order));
        }

        [Test]
        public void UpdateOrder_InvalidWeight_ThrowsException()
        {
            var order = GetValidOrder();
            order.OrderId = 1;
            order.Weight = 0;

            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.UpdateOrderAsync(order));
        }

        [Test]
        public void UpdateOrder_CustomerNotFound_ThrowsException()
        {
            var order = GetValidOrder();
            order.OrderId = 1;

            _customerDao.Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Customer?)null);

            Assert.ThrowsAsync<System.InvalidOperationException>(
                async () => await _orderService.UpdateOrderAsync(order));
        }

        [Test]
        public async Task UpdateOrder_NonExistingOrder_ReturnsFalse()
        {
            var order = GetValidOrder();
            order.OrderId = 1;

            _customerDao.Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetValidCustomer());

            _orderDao.Setup(x => x.UpdateAsync(
                    It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _orderService.UpdateOrderAsync(order);

            Assert.That(result, Is.False);
        }

        // DELETE ORDER

        [TestCase(0)]
        [TestCase(-1)]
        public void DeleteOrder_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<System.ArgumentException>(
                async () => await _orderService.DeleteOrderAsync(id));
        }

        [Test]
        public async Task DeleteOrder_ExistingOrder_ReturnsTrue()
        {
            _orderDao.Setup(x => x.DeleteAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _orderService.DeleteOrderAsync(1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task DeleteOrder_NonExistingOrder_ReturnsFalse()
        {
            _orderDao.Setup(x => x.DeleteAsync(
                    99, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _orderService.DeleteOrderAsync(99);

            Assert.That(result, Is.False);
        }
    }
}
