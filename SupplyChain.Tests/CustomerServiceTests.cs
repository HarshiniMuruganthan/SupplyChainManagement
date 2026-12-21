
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

        private Customer GetValidCustomer()
        {
            return new Customer
            {
                CustomerName = "Harshini",
                Phone = "9876543210",
                Email = "harshini@gmail.com",
                Address = "Coimbatore"
            };
        }

        // ADD CUSTOMER

        [Test]
        public async Task AddCustomer_ValidCustomer_ReturnsId()
        {
            var customer = GetValidCustomer();

            _customerDao.Setup(x => x.AddAsync(
                customer, It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            var result = await _service.AddCustomerAsync(customer);

            Assert.That(result, Is.EqualTo(1));
        }

        [Test]
        public void AddCustomer_NullCustomer_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.AddCustomerAsync(null!));
        }

        [Test]
        public void AddCustomer_NullName_ThrowsException()
        {
            var customer = GetValidCustomer();
            customer.CustomerName = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void AddCustomer_InvalidName_ThrowsException(string name)
        {
            var customer = GetValidCustomer();
            customer.CustomerName = name;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [Test]
        public void AddCustomer_NullPhone_ThrowsException()
        {
            var customer = GetValidCustomer();
            customer.Phone = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void AddCustomer_InvalidPhone_ThrowsException(string phone)
        {
            var customer = GetValidCustomer();
            customer.Phone = phone;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [Test]
        public void AddCustomer_NullEmail_ThrowsException()
        {
            var customer = GetValidCustomer();
            customer.Email = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("harshinigmail.com")]
        [TestCase("harshini@gmail")]
        public void AddCustomer_InvalidEmail_ThrowsException(string email)
        {
            var customer = GetValidCustomer();
            customer.Email = email;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [Test]
        public void AddCustomer_NullAddress_ThrowsException()
        {
            var customer = GetValidCustomer();
            customer.Address = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void AddCustomer_InvalidAddress_ThrowsException(string address)
        {
            var customer = GetValidCustomer();
            customer.Address = address;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.AddCustomerAsync(customer));
        }

        // GET CUSTOMER

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(-100)]
        public void GetCustomer_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.GetCustomerByIdAsync(id));
        }

        [Test]
        public async Task GetCustomer_ExistingId_ReturnsCustomer()
        {
            var customer = GetValidCustomer();
            customer.CustomerId = 1;

            _customerDao.Setup(x => x.GetByIdAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(customer);

            var result = await _service.GetCustomerByIdAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.CustomerId, Is.EqualTo(1));
        }

        [Test]
        public async Task GetCustomer_NonExistingId_ReturnsNull()
        {
            _customerDao.Setup(x => x.GetByIdAsync(
                99, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Customer?)null);

            var result = await _service.GetCustomerByIdAsync(99);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetAllCustomers_ReturnsCustomerList()
        {
            IReadOnlyList<Customer> customers =
                new List<Customer>
                {
                    GetValidCustomer(),
                    GetValidCustomer()
                };

            _customerDao.Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(customers);

            var result = await _service.GetAllCustomersAsync();

            Assert.That(result.Count, Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllCustomers_EmptyList_ReturnsEmptyList()
        {
            _customerDao.Setup(x => x.GetAllAsync(
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Customer>());

            var result = await _service.GetAllCustomersAsync();

            Assert.That(result, Is.Empty);
        }

        // UPDATE CUSTOMER

        [Test]
        public void UpdateCustomer_NullCustomer_ThrowsException()
        {
            Assert.ThrowsAsync<ArgumentNullException>(
                async () => await _service.UpdateCustomerAsync(null!));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void UpdateCustomer_InvalidId_ThrowsException(int id)
        {
            var customer = GetValidCustomer();
            customer.CustomerId = id;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCustomerAsync(customer));
        }

        [Test]
        public async Task UpdateCustomer_ValidCustomer_ReturnsTrue()
        {
            var customer = GetValidCustomer();
            customer.CustomerId = 1;

            _customerDao.Setup(x => x.UpdateAsync(
                customer, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _service.UpdateCustomerAsync(customer);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task UpdateCustomer_NonExistingCustomer_ReturnsFalse()
        {
            var customer = GetValidCustomer();
            customer.CustomerId = 1;

            _customerDao.Setup(x => x.UpdateAsync(
                customer, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _service.UpdateCustomerAsync(customer);

            Assert.That(result, Is.False);
        }

        [Test]
        public void UpdateCustomer_InvalidEmail_ThrowsException()
        {
            var customer = GetValidCustomer();
            customer.CustomerId = 1;
            customer.Email = "invalid";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCustomerAsync(customer));
        }

        [Test]
        public void UpdateCustomer_NullAddress_ThrowsException()
        {
            var customer = GetValidCustomer();
            customer.CustomerId = 1;
            customer.Address = null!;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCustomerAsync(customer));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void UpdateCustomer_MissingRequiredField_ThrowsException(string value)
        {
            var customer = GetValidCustomer();
            customer.CustomerId = 1;
            customer.Address = value;

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.UpdateCustomerAsync(customer));
        }

        // DELETE CUSTOMER

        [TestCase(0)]
        [TestCase(-1)]
        public void DeleteCustomer_InvalidId_ThrowsException(int id)
        {
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _service.DeleteCustomerAsync(id));
        }

        [Test]
        public async Task DeleteCustomer_ExistingCustomer_ReturnsTrue()
        {
            _customerDao.Setup(x => x.DeleteAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var result = await _service.DeleteCustomerAsync(1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task DeleteCustomer_NonExistingCustomer_ReturnsFalse()
        {
            _customerDao.Setup(x => x.DeleteAsync(
                99, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var result = await _service.DeleteCustomerAsync(99);

            Assert.That(result, Is.False);
        }
    }
}
