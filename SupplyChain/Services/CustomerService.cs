
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class CustomerService
    {
        private readonly ICustomerDao _customerDao;

        public CustomerService(ICustomerDao customerDao)
        {
            _customerDao = customerDao;
        }

        public async Task<int> AddCustomerAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (string.IsNullOrWhiteSpace(customer.CustomerName))
            {
                throw new ArgumentException(
                    "Customer name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Phone))
            {
                throw new ArgumentException(
                    "Customer phone number is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                throw new ArgumentException(
                    "Customer email is required.");
            }

            if (!customer.Email.Contains('@') ||
                !customer.Email.Contains('.'))
            {
                throw new ArgumentException(
                    "Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException(
                    "Customer address is required.");
            }

            return await _customerDao.AddAsync(
                customer, cancellationToken);
        }

        public async Task<Customer?> GetCustomerByIdAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            return await _customerDao.GetByIdAsync(
                customerId, cancellationToken);
        }

        public async Task<IReadOnlyList<Customer>> GetAllCustomersAsync(
            CancellationToken cancellationToken = default)
        {
            return await _customerDao.GetAllAsync(
                cancellationToken);
        }

        public async Task<bool> UpdateCustomerAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (customer.CustomerId <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(customer.CustomerName) ||
                string.IsNullOrWhiteSpace(customer.Phone) ||
                string.IsNullOrWhiteSpace(customer.Email) ||
                string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException(
                    "All customer fields are required.");
            }

            if (!customer.Email.Contains('@') ||
                !customer.Email.Contains('.'))
            {
                throw new ArgumentException(
                    "Please enter a valid email address.");
            }

            return await _customerDao.UpdateAsync(
                customer, cancellationToken);
        }

        public async Task<bool> DeleteCustomerAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException(
                    "Customer ID must be greater than zero.");
            }

            return await _customerDao.DeleteAsync(
                customerId, cancellationToken);
        }
    }
}
