
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface IOrderDao
    {
        Task<int> AddAsync(
            Order order,
            CancellationToken cancellationToken = default);

        Task<Order?> GetByIdAsync(
            int orderId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Order>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            Order order,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int orderId,
            CancellationToken cancellationToken = default);
    }
}
