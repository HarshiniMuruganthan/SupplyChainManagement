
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
                ORDER BY ScanTime, ScanId;";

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
                // Lock the shipment row to prevent concurrent scan updates.
                const string shipmentQuery = @"
                    SELECT OriginHubId, DestinationHubId, Status
                    FROM Shipments WITH (UPDLOCK, HOLDLOCK)
                    WHERE ShipmentId = @ShipmentId;";

                int originHubId;
                int destinationHubId;
                string shipmentStatus;

                await using (SqlCommand command =
                    new SqlCommand(shipmentQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@ShipmentId", scanEvent.ShipmentId);

                    await using SqlDataReader reader =
                        await command.ExecuteReaderAsync(cancellationToken);

                    if (!await reader.ReadAsync(cancellationToken))
                    {
                        throw new InvalidOperationException(
                            "Shipment not found.");
                    }

                    originHubId = reader.GetInt32(0);
                    destinationHubId = reader.GetInt32(1);
                    shipmentStatus = reader.GetString(2);
                }

                if (shipmentStatus == "Delivered")
                {
                    throw new InvalidOperationException(
                        "Delivered shipments cannot be modified.");
                }

                // Retrieve the latest scan while holding the shipment lock.
                const string historyQuery = @"
                    SELECT TOP 1 HubId, ScanType, ScanTime
                    FROM ScanEvents
                    WHERE ShipmentId = @ShipmentId
                    ORDER BY ScanTime DESC, ScanId DESC;";

                int? lastHubId = null;
                string? lastScanType = null;
                DateTime? lastScanTime = null;

                await using (SqlCommand command =
                    new SqlCommand(historyQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@ShipmentId", scanEvent.ShipmentId);

                    await using SqlDataReader reader =
                        await command.ExecuteReaderAsync(cancellationToken);

                    if (await reader.ReadAsync(cancellationToken))
                    {
                        lastHubId = reader.GetInt32(0);
                        lastScanType = reader.GetString(1);
                        lastScanTime = reader.GetDateTime(2);
                    }
                }

                // Ensure every new scan has a later timestamp.
                if (lastScanTime.HasValue &&
                    scanEvent.ScanTime <= lastScanTime.Value)
                {
                    throw new InvalidOperationException(
                        "New scan time must be later than the previous scan.");
                }

                string newStatus;
                bool setDispatchTime = false;

                // Validate the scan sequence.
                if (lastHubId == null)
                {
                    // First scan must be Departure from origin.
                    if (scanEvent.ScanType != "Departure" ||
                        scanEvent.HubId != originHubId)
                    {
                        throw new InvalidOperationException(
                            "The first scan must be a departure from the origin hub.");
                    }

                    newStatus = "InTransit";
                    setDispatchTime = true;
                }
                else if (lastScanType == "Departure")
                {
                    // Arrival must follow Departure.
                    if (scanEvent.ScanType != "Arrival")
                    {
                        throw new InvalidOperationException(
                            "An arrival scan is required after departure.");
                    }

                    if (scanEvent.HubId == lastHubId ||
                        scanEvent.HubId == originHubId)
                    {
                        throw new InvalidOperationException(
                            "Invalid arrival hub.");
                    }

                    newStatus = scanEvent.HubId == destinationHubId
                        ? "OutForDelivery"
                        : "InTransit";
                }
                else
                {
                    // Departure must follow Arrival at the same hub.
                    if (scanEvent.ScanType != "Departure")
                    {
                        throw new InvalidOperationException(
                            "A departure scan is required after arrival.");
                    }

                    if (scanEvent.HubId != lastHubId)
                    {
                        throw new InvalidOperationException(
                            "Departure must be from the hub where the shipment arrived.");
                    }

                    if (scanEvent.HubId == destinationHubId)
                    {
                        throw new InvalidOperationException(
                            "Shipment has reached its destination and cannot depart again.");
                    }

                    newStatus = "InTransit";
                }

                // Insert the validated scan.
                const string insertQuery = @"
                    INSERT INTO ScanEvents
                        (ShipmentId, HubId, ScanType, ScanTime)
                    OUTPUT INSERTED.ScanId
                    VALUES
                        (@ShipmentId, @HubId, @ScanType, @ScanTime);";

                int scanId;

                await using (SqlCommand command =
                    new SqlCommand(insertQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@ShipmentId", scanEvent.ShipmentId);

                    command.Parameters.AddWithValue(
                        "@HubId", scanEvent.HubId);

                    command.Parameters.AddWithValue(
                        "@ScanType", scanEvent.ScanType);

                    command.Parameters.AddWithValue(
                        "@ScanTime", scanEvent.ScanTime);

                    object? result =
                        await command.ExecuteScalarAsync(cancellationToken);

                    scanId = Convert.ToInt32(result);
                }

                // Update shipment status in the same transaction.
                string updateQuery = setDispatchTime
                    ? @"
                        UPDATE Shipments
                        SET Status = @Status,
                            DispatchTime = @DispatchTime
                        WHERE ShipmentId = @ShipmentId;"
                    : @"
                        UPDATE Shipments
                        SET Status = @Status
                        WHERE ShipmentId = @ShipmentId;";

                await using (SqlCommand command =
                    new SqlCommand(updateQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@Status", newStatus);

                    command.Parameters.AddWithValue(
                        "@ShipmentId", scanEvent.ShipmentId);

                    if (setDispatchTime)
                    {
                        command.Parameters.AddWithValue(
                            "@DispatchTime", scanEvent.ScanTime);
                    }

                    int rowsAffected =
                        await command.ExecuteNonQueryAsync(cancellationToken);

                    if (rowsAffected == 0)
                    {
                        throw new InvalidOperationException(
                            "Shipment status update failed.");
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
