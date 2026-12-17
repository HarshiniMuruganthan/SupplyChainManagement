
namespace SupplyChain.Entity
{
    public class Shipment
    {
        public int ShipmentId { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;

        public int CarrierId { get; set; }

        public int OriginHubId { get; set; }

        public int DestinationHubId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? DispatchTime { get; set; }

        public DateTime ETA { get; set; }

        public DateTime? DeliveredAt { get; set; }

        public string Status { get; set; } = "Created";
    }
}
