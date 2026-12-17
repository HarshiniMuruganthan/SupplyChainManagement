
namespace SupplyChain.Entity
{
    public class CarrierDeliveryReport
    {
        public int CarrierId { get; set; }
        public string CarrierName { get; set; } = string.Empty;
        public int TotalDeliveredShipments { get; set; }
        public int OnTimeDeliveries { get; set; }
        public int LateDeliveries { get; set; }
        public decimal OnTimeDeliveryPercentage { get; set; }
    }
}
