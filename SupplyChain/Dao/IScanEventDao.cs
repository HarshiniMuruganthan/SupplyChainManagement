
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface IScanEventDao
    {
        Task<IReadOnlyList<ScanEvent>> GetByShipmentIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default);

        Task<int> RecordScanAsync(
            ScanEvent scanEvent,
            string newShipmentStatus,
            bool setDispatchTime,
            CancellationToken cancellationToken = default);
    }
}
