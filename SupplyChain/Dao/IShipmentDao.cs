
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface IShipmentDao
    {
        // Create shipment and link its orders
        Task<int> CreateShipmentAsync(
            Shipment shipment,
            IReadOnlyList<int> orderIds,
            CancellationToken cancellationToken = default);

        // Get shipment using its ID
        Task<Shipment?> GetByIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default);

        // Get shipment using tracking number
        Task<Shipment?> GetByTrackingNumberAsync(
            string trackingNumber,
            CancellationToken cancellationToken = default);

        // Get all shipments
        Task<IReadOnlyList<Shipment>> GetAllAsync(
            CancellationToken cancellationToken = default);

        // Update shipment details
        Task<bool> UpdateAsync(
            Shipment shipment,
            CancellationToken cancellationToken = default);


        Task<bool> MarkAsDeliveredAsync(
            int shipmentId,
            DateTime deliveredAt,
            CancellationToken cancellationToken = default);


        Task<IReadOnlyList<Shipment>> GetOverdueShipmentsAsync(
            DateTime currentTime,
            CancellationToken cancellationToken = default);


        Task<IReadOnlyList<int>> GetOrderIdsByShipmentIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default);



    }
}
