using SupplyChain.Entity;
namespace SupplyChain.Dao
{
    public interface ICustomerDao
    {
        // Insert a new customer
        Task<int> AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default);
        // Retrieve a customer using ID
        Task<Customer?> GetByIdAsync(
            int customerId,
            CancellationToken cancellationToken = default);
        // Retrieve all customers
        Task<IReadOnlyList<Customer>> GetAllAsync(
            CancellationToken cancellationToken = default);
        // Update customer information
        Task<bool> UpdateAsync(
            Customer customer,
            CancellationToken cancellationToken = default);
        // Delete a customer
        Task<bool> DeleteAsync(
            int customerId,
            CancellationToken cancellationToken = default);
    }
}
