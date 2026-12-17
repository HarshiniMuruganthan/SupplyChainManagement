
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class ScanEventService
    {
        private readonly IScanEventDao _scanEventDao;
        private readonly IShipmentDao _shipmentDao;
        private readonly IHubDao _hubDao;

        public ScanEventService(
            IScanEventDao scanEventDao,
            IShipmentDao shipmentDao,
            IHubDao hubDao)
        {
            _scanEventDao = scanEventDao;
            _shipmentDao = shipmentDao;
            _hubDao = hubDao;
        }

        public async Task<int> RecordScanAsync(
            int shipmentId,
            int hubId,
            string scanType,
            CancellationToken cancellationToken = default)
        {
            if (shipmentId <= 0)
                throw new ArgumentException("Invalid shipment ID.");

            if (hubId <= 0)
                throw new ArgumentException("Invalid hub ID.");

            if (scanType != "Arrival" && scanType != "Departure")
                throw new ArgumentException(
                    "Scan type must be Arrival or Departure.");

            Shipment? shipment =
                await _shipmentDao.GetByIdAsync(
                    shipmentId, cancellationToken);

            if (shipment == null)
                throw new InvalidOperationException(
                    "Shipment not found.");

            if (shipment.Status == "Delivered")
                throw new InvalidOperationException(
                    "Delivered shipments cannot be modified.");

            Hub? hub =
                await _hubDao.GetByIdAsync(hubId, cancellationToken);

            if (hub == null)
                throw new InvalidOperationException("Hub not found.");

            IReadOnlyList<ScanEvent> history =
                await _scanEventDao.GetByShipmentIdAsync(
                    shipmentId, cancellationToken);

            string newStatus;
            bool setDispatchTime = false;

            if (history.Count == 0)
            {
                if (scanType != "Departure" ||
                    hubId != shipment.OriginHubId)
                {
                    throw new InvalidOperationException(
                        "The first scan must be a departure from the origin hub.");
                }

                newStatus = "InTransit";
                setDispatchTime = true;
            }
            else
            {
                ScanEvent lastScan = history[history.Count - 1];

                if (lastScan.ScanType == "Departure")
                {
                    if (scanType != "Arrival")
                    {
                        throw new InvalidOperationException(
                            "An arrival scan is required after departure.");
                    }

                    if (hubId == lastScan.HubId)
                    {
                        throw new InvalidOperationException(
                            "Arrival hub must differ from departure hub.");
                    }

                    if (hubId == shipment.OriginHubId)
                    {
                        throw new InvalidOperationException(
                            "Shipment cannot return to its origin hub.");
                    }

                    if (hubId == shipment.DestinationHubId)
                    {
                        newStatus = "OutForDelivery";
                    }
                    else
                    {
                        newStatus = "InTransit";
                    }
                }
                else
                {
                    if (scanType != "Departure")
                    {
                        throw new InvalidOperationException(
                            "A departure scan is required after arrival.");
                    }

                    if (hubId != lastScan.HubId)
                    {
                        throw new InvalidOperationException(
                            "Departure must be from the hub where the shipment arrived.");
                    }

                    if (hubId == shipment.DestinationHubId)
                    {
                        throw new InvalidOperationException(
                            "Shipment has reached its destination and cannot depart again.");
                    }

                    newStatus = "InTransit";
                }
            }

            ScanEvent scanEvent = new ScanEvent
            {
                ShipmentId = shipmentId,
                HubId = hubId,
                ScanType = scanType,
                ScanTime = DateTime.Now
            };

            return await _scanEventDao.RecordScanAsync(
                scanEvent,
                newStatus,
                setDispatchTime,
                cancellationToken);
        }

        public async Task<IReadOnlyList<ScanEvent>> GetScanHistoryAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            if (shipmentId <= 0)
                throw new ArgumentException("Invalid shipment ID.");

            Shipment? shipment =
                await _shipmentDao.GetByIdAsync(
                    shipmentId, cancellationToken);

            if (shipment == null)
                throw new InvalidOperationException(
                    "Shipment not found.");

            return await _scanEventDao.GetByShipmentIdAsync(
                shipmentId, cancellationToken);
        }

        public async Task MarkAsDeliveredAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            if (shipmentId <= 0)
                throw new ArgumentException("Invalid shipment ID.");

            Shipment? shipment =
                await _shipmentDao.GetByIdAsync(
                    shipmentId, cancellationToken);

            if (shipment == null)
                throw new InvalidOperationException(
                    "Shipment not found.");

            if (shipment.Status != "OutForDelivery")
                throw new InvalidOperationException(
                    "Shipment must reach the destination before delivery confirmation.");

            bool updated = await _shipmentDao.MarkAsDeliveredAsync(
                shipmentId,
                DateTime.Now,
                cancellationToken);

            if (!updated)
                throw new InvalidOperationException(
                    "Delivery confirmation failed. Please check the shipment status.");

            Console.WriteLine("Shipment marked as delivered successfully!");
        }


    }
}
