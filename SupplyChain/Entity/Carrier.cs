
namespace SupplyChain.Entity
{
    public class Carrier
    {
        public int CarrierId { get; set; }

        public string CarrierName { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public bool FragileCertified { get; set; }
    }
}
