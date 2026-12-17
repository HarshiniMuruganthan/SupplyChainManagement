
namespace SupplyChain.Entity
{
    public class ExceptionSummaryReport
    {
        public string ExceptionType { get; set; } = string.Empty;
        public int TotalExceptions { get; set; }
        public int OpenExceptions { get; set; }
        public int ResolvedExceptions { get; set; }
    }
}
