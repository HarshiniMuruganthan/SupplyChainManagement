
namespace SupplyChain.Entity
{
    public class ScanEvent
    {
        public int ScanId { get; set; }

        public int ShipmentId { get; set; }

        public int HubId { get; set; }

        public string ScanType { get; set; } = string.Empty;

        public DateTime ScanTime { get; set; }
    }
}
