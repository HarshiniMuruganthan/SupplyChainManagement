
using SupplyChain.Entity;

namespace SupplyChain.Dao
{
    public interface IReportDao
    {
        // Carrier delivery performance report
        Task<IReadOnlyList<CarrierDeliveryReport>>
            GetCarrierDeliveryPerformanceAsync(
                CancellationToken cancellationToken = default);

        // Average transit time by route report
        Task<IReadOnlyList<RouteTransitReport>>
            GetAverageTransitTimeByRouteAsync(
                CancellationToken cancellationToken = default);

        // Exception summary report
        Task<IReadOnlyList<ExceptionSummaryReport>>
            GetExceptionSummaryByTypeAsync(
                CancellationToken cancellationToken = default);
    }
}
