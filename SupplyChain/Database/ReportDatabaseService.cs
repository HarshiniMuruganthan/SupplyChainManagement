
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;

namespace SupplyChain.Database
{
    public class ReportDatabaseService : IReportDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ReportDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // 1. Carrier delivery performance
        public async Task<IReadOnlyList<CarrierDeliveryReport>>
            GetCarrierDeliveryPerformanceAsync(
                CancellationToken cancellationToken = default)
        {
            List<CarrierDeliveryReport> reports = new();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT CarrierId, CarrierName,
                       TotalDeliveredShipments,
                       OnTimeDeliveries,
                       LateDeliveries,
                       OnTimeDeliveryPercentage
                FROM dbo.vw_CarrierDeliveryPerformance";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                reports.Add(new CarrierDeliveryReport
                {
                    CarrierId = reader.GetInt32(
                        reader.GetOrdinal("CarrierId")),

                    CarrierName = reader.GetString(
                        reader.GetOrdinal("CarrierName")),

                    TotalDeliveredShipments = reader.GetInt32(
                        reader.GetOrdinal("TotalDeliveredShipments")),

                    OnTimeDeliveries = reader.GetInt32(
                        reader.GetOrdinal("OnTimeDeliveries")),

                    LateDeliveries = reader.GetInt32(
                        reader.GetOrdinal("LateDeliveries")),

                    OnTimeDeliveryPercentage = reader.GetDecimal(
                        reader.GetOrdinal("OnTimeDeliveryPercentage"))
                });
            }

            return reports;
        }

        // 2. Average transit time by route
        public async Task<IReadOnlyList<RouteTransitReport>>
            GetAverageTransitTimeByRouteAsync(
                CancellationToken cancellationToken = default)
        {
            List<RouteTransitReport> reports = new();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT OriginHubId, OriginHub,
                       DestinationHubId, DestinationHub,
                       TotalDeliveredShipments,
                       AverageTransitHours
                FROM dbo.vw_AverageTransitTimeByRoute";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                reports.Add(new RouteTransitReport
                {
                    OriginHubId = reader.GetInt32(
                        reader.GetOrdinal("OriginHubId")),

                    OriginHub = reader.GetString(
                        reader.GetOrdinal("OriginHub")),

                    DestinationHubId = reader.GetInt32(
                        reader.GetOrdinal("DestinationHubId")),

                    DestinationHub = reader.GetString(
                        reader.GetOrdinal("DestinationHub")),

                    TotalDeliveredShipments = reader.GetInt32(
                        reader.GetOrdinal("TotalDeliveredShipments")),

                    AverageTransitHours = reader.GetDecimal(
                        reader.GetOrdinal("AverageTransitHours"))
                });
            }

            return reports;
        }

        // 3. Exception summary by type
        public async Task<IReadOnlyList<ExceptionSummaryReport>>
            GetExceptionSummaryByTypeAsync(
                CancellationToken cancellationToken = default)
        {
            List<ExceptionSummaryReport> reports = new();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT ExceptionType, TotalExceptions,
                       OpenExceptions, ResolvedExceptions
                FROM dbo.vw_ExceptionCasesByType";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                reports.Add(new ExceptionSummaryReport
                {
                    ExceptionType = reader.GetString(
                        reader.GetOrdinal("ExceptionType")),

                    TotalExceptions = reader.GetInt32(
                        reader.GetOrdinal("TotalExceptions")),

                    OpenExceptions = reader.GetInt32(
                        reader.GetOrdinal("OpenExceptions")),

                    ResolvedExceptions = reader.GetInt32(
                        reader.GetOrdinal("ResolvedExceptions"))
                });
            }

            return reports;
        }
    }
}
