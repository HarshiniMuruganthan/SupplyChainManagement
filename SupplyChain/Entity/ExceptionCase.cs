
namespace SupplyChain.Entity
{
    public class ExceptionCase
    {
        public int ExceptionId { get; set; }

        public int ShipmentId { get; set; }

        public string ExceptionType { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime OpenedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public string Status { get; set; } = "Open";
    }
}
