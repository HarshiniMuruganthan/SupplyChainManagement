
namespace SupplyChain.Entity
{
    public class Order
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal Weight { get; set; }

        public bool IsFragile { get; set; }

        public decimal FreightCharge { get; set; }
    }
}
