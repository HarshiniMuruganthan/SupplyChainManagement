
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface ICarrierDao
    {
        Task<int> AddAsync(
            Carrier carrier,
            CancellationToken cancellationToken = default);

        Task<Carrier?> GetByIdAsync(
            int carrierId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Carrier>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(
            Carrier carrier,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(
            int carrierId,
            CancellationToken cancellationToken = default);
    }
}
