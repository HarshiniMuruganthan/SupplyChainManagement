
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class ShipmentService
    {
        private readonly IShipmentDao _shipmentDao;
        private readonly IOrderDao _orderDao;
        private readonly ICarrierDao _carrierDao;
        private readonly IHubDao _hubDao;

        public ShipmentService(
            IShipmentDao shipmentDao,
            IOrderDao orderDao,
            ICarrierDao carrierDao,
            IHubDao hubDao)
        {
            _shipmentDao = shipmentDao;
            _orderDao = orderDao;
            _carrierDao = carrierDao;
            _hubDao = hubDao;
        }

        // Create a new shipment
        public async Task<int> CreateShipmentAsync(
            Shipment shipment,
            IReadOnlyList<int> orderIds,
            CancellationToken cancellationToken = default)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            if (string.IsNullOrWhiteSpace(shipment.TrackingNumber))
                throw new ArgumentException("Tracking number is required.");

            if (shipment.CarrierId <= 0)
                throw new ArgumentException("Invalid carrier ID.");

            if (shipment.OriginHubId <= 0 ||
                shipment.DestinationHubId <= 0)
                throw new ArgumentException("Invalid hub ID.");

            if (shipment.OriginHubId == shipment.DestinationHubId)
                throw new ArgumentException(
                    "Origin and destination hubs must be different.");

            if (shipment.ETA <= DateTime.Now)
                throw new ArgumentException("ETA must be in the future.");

            if (orderIds == null || orderIds.Count == 0)
                throw new ArgumentException(
                    "At least one order must be selected.");

            if (orderIds.Any(id => id <= 0))
                throw new ArgumentException(
                    "Order IDs must be greater than zero.");

            if (orderIds.Distinct().Count() != orderIds.Count)
                throw new ArgumentException(
                    "Duplicate order IDs are not allowed.");

            Carrier? carrier = await _carrierDao.GetByIdAsync(
                shipment.CarrierId, cancellationToken);

            if (carrier == null)
                throw new InvalidOperationException("Carrier does not exist.");

            Hub? originHub = await _hubDao.GetByIdAsync(
                shipment.OriginHubId, cancellationToken);

            if (originHub == null)
                throw new InvalidOperationException("Origin hub does not exist.");

            Hub? destinationHub = await _hubDao.GetByIdAsync(
                shipment.DestinationHubId, cancellationToken);

            if (destinationHub == null)
                throw new InvalidOperationException(
                    "Destination hub does not exist.");

            // Check all selected orders
            bool hasFragileOrder = false;

            foreach (int orderId in orderIds)
            {
                Order? order = await _orderDao.GetByIdAsync(
                    orderId, cancellationToken);

                if (order == null)
                    throw new InvalidOperationException(
                        $"Order ID {orderId} does not exist.");

                if (order.IsFragile)
                    hasFragileOrder = true;
            }

            // BR3: Fragile orders require a certified carrier
            if (hasFragileOrder && !carrier.FragileCertified)
                throw new InvalidOperationException(
                    "This shipment contains fragile orders. " +
                    "Select a fragile-certified carrier.");

            shipment.CreatedAt = DateTime.Now;
            shipment.DispatchTime = null;
            shipment.DeliveredAt = null;
            shipment.Status = "Created";

            return await _shipmentDao.CreateShipmentAsync(
                shipment, orderIds, cancellationToken);
        }

        // Get shipment by ID
        public async Task<Shipment?> GetShipmentByIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            if (shipmentId <= 0)
                throw new ArgumentException(
                    "Shipment ID must be greater than zero.");

            return await _shipmentDao.GetByIdAsync(
                shipmentId, cancellationToken);
        }

        // Get shipment by tracking number
        public async Task<Shipment?> GetShipmentByTrackingNumberAsync(
            string trackingNumber,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
                throw new ArgumentException(
                    "Tracking number is required.");

            return await _shipmentDao.GetByTrackingNumberAsync(
                trackingNumber.Trim(), cancellationToken);
        }

        // Get all shipments
        public async Task<IReadOnlyList<Shipment>> GetAllShipmentsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _shipmentDao.GetAllAsync(cancellationToken);
        }

        // Update shipment
        public async Task<bool> UpdateShipmentAsync(
            Shipment shipment,
            CancellationToken cancellationToken = default)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));

            if (shipment.ShipmentId <= 0)
                throw new ArgumentException("Invalid shipment ID.");

            Shipment? existingShipment =
                await _shipmentDao.GetByIdAsync(
                    shipment.ShipmentId, cancellationToken);

            if (existingShipment == null)
                return false;

            // BR4: Delivered shipments cannot be modified
            if (existingShipment.Status == "Delivered")
                throw new InvalidOperationException(
                    "Delivered shipments cannot be modified.");

            if (string.IsNullOrWhiteSpace(shipment.TrackingNumber))
                throw new ArgumentException(
                    "Tracking number is required.");

            if (shipment.CarrierId <= 0 ||
                shipment.OriginHubId <= 0 ||
                shipment.DestinationHubId <= 0)
                throw new ArgumentException(
                    "Invalid carrier or hub ID.");

            if (shipment.OriginHubId == shipment.DestinationHubId)
                throw new ArgumentException(
                    "Origin and destination hubs must be different.");

            Carrier? carrier = await _carrierDao.GetByIdAsync(
                shipment.CarrierId, cancellationToken);

            Hub? originHub = await _hubDao.GetByIdAsync(
                shipment.OriginHubId, cancellationToken);

            Hub? destinationHub = await _hubDao.GetByIdAsync(
                shipment.DestinationHubId, cancellationToken);

            if (carrier == null || originHub == null ||
                destinationHub == null)
                throw new InvalidOperationException(
                    "Invalid carrier or hub selection.");

            // BR3: Retrieve the orders already linked to this shipment
            IReadOnlyList<int> existingOrderIds =
                await _shipmentDao.GetOrderIdsByShipmentIdAsync(
                    shipment.ShipmentId, cancellationToken);

            bool hasFragileOrder = false;

            foreach (int orderId in existingOrderIds)
            {
                Order? order = await _orderDao.GetByIdAsync(
                    orderId, cancellationToken);

                if (order == null)
                    throw new InvalidOperationException(
                        $"Order ID {orderId} does not exist.");

                if (order.IsFragile)
                    hasFragileOrder = true;
            }

            // Reject an uncertified carrier for fragile shipments
            if (hasFragileOrder && !carrier.FragileCertified)
                throw new InvalidOperationException(
                    "This shipment contains fragile orders. " +
                    "Select a fragile-certified carrier.");

            // Preserve creation date
            shipment.CreatedAt = existingShipment.CreatedAt;

            return await _shipmentDao.UpdateAsync(
                shipment, cancellationToken);
        }
    }
}
