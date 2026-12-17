
using SupplyChain.Dao;
using SupplyChain.Entity;

namespace SupplyChain.Services
{
    public class ReportService
    {
        private readonly IReportDao _reportDao;

        public ReportService(IReportDao reportDao)
        {
            _reportDao = reportDao;
        }

        // 1. Get carrier delivery performance
        public async Task<IReadOnlyList<CarrierDeliveryReport>>
            GetCarrierDeliveryPerformanceAsync(
                CancellationToken cancellationToken = default)
        {
            return await _reportDao.GetCarrierDeliveryPerformanceAsync(
                cancellationToken);
        }

        // 2. Get average transit time by route
        public async Task<IReadOnlyList<RouteTransitReport>>
            GetAverageTransitTimeByRouteAsync(
                CancellationToken cancellationToken = default)
        {
            return await _reportDao.GetAverageTransitTimeByRouteAsync(
                cancellationToken);
        }

        // 3. Get exception summary by type
        public async Task<IReadOnlyList<ExceptionSummaryReport>>
            GetExceptionSummaryByTypeAsync(
                CancellationToken cancellationToken = default)
        {
            return await _reportDao.GetExceptionSummaryByTypeAsync(
                cancellationToken);
        }
    }
}
