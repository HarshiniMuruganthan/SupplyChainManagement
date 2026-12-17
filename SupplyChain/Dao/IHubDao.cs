
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface IHubDao
    {
        Task<int> AddAsync(
            Hub hub,
            CancellationToken cancellationToken = default);

        Task<Hub?> GetByIdAsync(
            int hubId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Hub>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            Hub hub,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int hubId,
            CancellationToken cancellationToken = default);
    }
}
