
using NUnit.Framework;
using Moq;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Services;

namespace SupplyChain.Tests
{
    public class CustomerServiceTests
    {
        private Mock<ICustomerDao> _customerDao = null!;
        private CustomerService _service = null!;

        [SetUp]
        public void Setup()
        {
            _customerDao = new Mock<ICustomerDao>();
            _service = new CustomerService(_customerDao.Object);
        }

        private Customer CreateValidCustomer()
        {
            return new Customer
            {
                CustomerName = "Harshini",
                Phone = "9876543210",
                Email = "harshini@gmail.com",
                Address = "Coimbatore"
            };
        }

        // 1. Valid customer should be added.
        [Test]
        public async Task AddCustomerAsync_ValidCustomer_Succeeds()
        {
            Customer customer = CreateValidCustomer();

            _customerDao
                .Setup(x => x.AddAsync(
                    customer, It.IsAny<CancellationToken>()))
                .ReturnsAsync(101);

            int result = await _service.AddCustomerAsync(customer);

            Assert.That(result, Is.EqualTo(101));

            _customerDao.Verify(x => x.AddAsync(
                customer, It.IsAny<CancellationToken>()), Times.Once);
        }

        // 2. Invalid email should be rejected.
        [Test]
        public void AddCustomerAsync_InvalidEmail_ThrowsException()
        {
            Customer customer = CreateValidCustomer();
            customer.Email = "invalid-email";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));

            _customerDao.Verify(x => x.AddAsync(
                It.IsAny<Customer>(),
                It.IsAny<CancellationToken>()), Times.Never);
        }

        // 3. Customer should be retrieved by ID.
        [Test]
        public async Task GetCustomerByIdAsync_ValidId_ReturnsCustomer()
        {
            Customer customer = CreateValidCustomer();
            customer.CustomerId = 1;

            _customerDao
                .Setup(x => x.GetByIdAsync(
                    1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            Customer? result =
                await _service.GetCustomerByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.CustomerName, Is.EqualTo("Harshini"));
        }
    }
}
