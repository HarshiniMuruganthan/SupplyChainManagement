
namespace SupplyChain.Entity
{
    public class RouteTransitReport
    {
        public int OriginHubId { get; set; }
        public string OriginHub { get; set; } = string.Empty;
        public int DestinationHubId { get; set; }
        public string DestinationHub { get; set; } = string.Empty;
        public int TotalDeliveredShipments { get; set; }
        public decimal AverageTransitHours { get; set; }
    }
}
