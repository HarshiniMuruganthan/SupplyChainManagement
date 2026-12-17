
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface IExceptionCaseDao
    {
        Task<int> OpenIfNotExistsAsync(
            ExceptionCase exceptionCase,
            CancellationToken cancellationToken = default);

        Task<ExceptionCase?> GetByIdAsync(
            int exceptionId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ExceptionCase>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ExceptionCase>> GetByShipmentIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default);

        Task<bool> ResolveAsync(
            int exceptionId,
            DateTime resolvedAt,
            CancellationToken cancellationToken = default);
    }
}
