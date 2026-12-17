
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;

namespace SupplyChain.Database
{
    public class ScanEventDatabaseService : IScanEventDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ScanEventDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IReadOnlyList<ScanEvent>> GetByShipmentIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            List<ScanEvent> scanEvents = new List<ScanEvent>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT ScanId, ShipmentId, HubId, ScanType, ScanTime
                FROM ScanEvents
                WHERE ShipmentId = @ShipmentId
                ORDER BY ScanTime, ScanId";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ShipmentId", shipmentId);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                ScanEvent scanEvent = new ScanEvent
                {
                    ScanId = reader.GetInt32(0),
                    ShipmentId = reader.GetInt32(1),
                    HubId = reader.GetInt32(2),
                    ScanType = reader.GetString(3),
                    ScanTime = reader.GetDateTime(4)
                };

                scanEvents.Add(scanEvent);
            }

            return scanEvents;
        }

        public async Task<int> RecordScanAsync(
            ScanEvent scanEvent,
            string newShipmentStatus,
            bool setDispatchTime,
            CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlTransaction transaction =
                (SqlTransaction)await connection.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                string insertQuery = @"
                    INSERT INTO ScanEvents
                    (ShipmentId, HubId, ScanType, ScanTime)
                    OUTPUT INSERTED.ScanId
                    VALUES
                    (@ShipmentId, @HubId, @ScanType, @ScanTime)";

                int scanId;

                await using (SqlCommand insertCommand =
                    new SqlCommand(insertQuery, connection, transaction))
                {
                    insertCommand.Parameters.AddWithValue(
                        "@ShipmentId", scanEvent.ShipmentId);

                    insertCommand.Parameters.AddWithValue(
                        "@HubId", scanEvent.HubId);

                    insertCommand.Parameters.AddWithValue(
                        "@ScanType", scanEvent.ScanType);

                    insertCommand.Parameters.AddWithValue(
                        "@ScanTime", scanEvent.ScanTime);

                    object? result = await insertCommand.ExecuteScalarAsync(
                        cancellationToken);

                    scanId = Convert.ToInt32(result);
                }

                string updateQuery;

                if (setDispatchTime)
                {
                    updateQuery = @"
                        UPDATE Shipments
                        SET Status = @Status,
                            DispatchTime = @DispatchTime
                        WHERE ShipmentId = @ShipmentId";
                }
                else
                {
                    updateQuery = @"
                        UPDATE Shipments
                        SET Status = @Status
                        WHERE ShipmentId = @ShipmentId";
                }

                await using (SqlCommand updateCommand =
                    new SqlCommand(updateQuery, connection, transaction))
                {
                    updateCommand.Parameters.AddWithValue(
                        "@Status", newShipmentStatus);

                    updateCommand.Parameters.AddWithValue(
                        "@ShipmentId", scanEvent.ShipmentId);

                    if (setDispatchTime)
                    {
                        updateCommand.Parameters.AddWithValue(
                            "@DispatchTime", scanEvent.ScanTime);
                    }

                    int rowsAffected =
                        await updateCommand.ExecuteNonQueryAsync(
                            cancellationToken);

                    if (rowsAffected == 0)
                    {
                        throw new InvalidOperationException(
                            "Shipment was not found.");
                    }
                }

                await transaction.CommitAsync(cancellationToken);

                return scanId;
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }
    }
}
