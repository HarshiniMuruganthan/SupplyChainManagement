
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;

namespace SupplyChain.Database
{
    public class ShipmentDatabaseService : IShipmentDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ShipmentDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Create shipment and link orders using SQL transaction
        public async Task<int> CreateShipmentAsync(
            Shipment shipment,
            IReadOnlyList<int> orderIds,
            CancellationToken cancellationToken = default)
        {
            const string shipmentQuery = @"
                INSERT INTO Shipments
                (TrackingNumber, CarrierId, OriginHubId,
                 DestinationHubId, CreatedAt, DispatchTime,
                 ETA, DeliveredAt, Status)
                OUTPUT INSERTED.ShipmentId
                VALUES
                (@TrackingNumber, @CarrierId, @OriginHubId,
                 @DestinationHubId, @CreatedAt, @DispatchTime,
                 @ETA, @DeliveredAt, @Status);";

            const string orderQuery = @"
                INSERT INTO ShipmentOrders
                (ShipmentId, OrderId)
                VALUES
                (@ShipmentId, @OrderId);";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlTransaction transaction =
                (SqlTransaction)await connection.BeginTransactionAsync(
                    cancellationToken);

            try
            {
                int shipmentId;

                // Step 1: Insert shipment
                await using (SqlCommand command =
                    new SqlCommand(shipmentQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@TrackingNumber", shipment.TrackingNumber);

                    command.Parameters.AddWithValue(
                        "@CarrierId", shipment.CarrierId);

                    command.Parameters.AddWithValue(
                        "@OriginHubId", shipment.OriginHubId);

                    command.Parameters.AddWithValue(
                        "@DestinationHubId", shipment.DestinationHubId);

                    command.Parameters.AddWithValue(
                        "@CreatedAt", shipment.CreatedAt);

                    command.Parameters.AddWithValue(
                        "@DispatchTime",
                        (object?)shipment.DispatchTime ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ETA", shipment.ETA);

                    command.Parameters.AddWithValue(
                        "@DeliveredAt",
                        (object?)shipment.DeliveredAt ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Status", shipment.Status);

                    object? result =
                        await command.ExecuteScalarAsync(cancellationToken);

                    shipmentId = Convert.ToInt32(result);
                }

                // Step 2: Link orders to the shipment
                foreach (int orderId in orderIds)
                {
                    await using SqlCommand orderCommand =
                        new SqlCommand(orderQuery, connection, transaction);

                    orderCommand.Parameters.AddWithValue(
                        "@ShipmentId", shipmentId);

                    orderCommand.Parameters.AddWithValue(
                        "@OrderId", orderId);

                    await orderCommand.ExecuteNonQueryAsync(
                        cancellationToken);
                }

                // Step 3: Commit transaction
                await transaction.CommitAsync(cancellationToken);

                return shipmentId;
            }
            catch
            {
                // Roll back all changes if any operation fails
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        // Get shipment by ID
        public async Task<Shipment?> GetByIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT ShipmentId, TrackingNumber, CarrierId,
                       OriginHubId, DestinationHubId, CreatedAt,
                       DispatchTime, ETA, DeliveredAt, Status
                FROM Shipments
                WHERE ShipmentId = @ShipmentId;";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ShipmentId", shipmentId);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return MapShipment(reader);
            }

            return null;
        }

        // Get shipment by tracking number
        public async Task<Shipment?> GetByTrackingNumberAsync(
            string trackingNumber,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT ShipmentId, TrackingNumber, CarrierId,
                       OriginHubId, DestinationHubId, CreatedAt,
                       DispatchTime, ETA, DeliveredAt, Status
                FROM Shipments
                WHERE TrackingNumber = @TrackingNumber;";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@TrackingNumber", trackingNumber);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return MapShipment(reader);
            }

            return null;
        }

        // Get all shipments
        public async Task<IReadOnlyList<Shipment>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT ShipmentId, TrackingNumber, CarrierId,
                       OriginHubId, DestinationHubId, CreatedAt,
                       DispatchTime, ETA, DeliveredAt, Status
                FROM Shipments
                ORDER BY ShipmentId;";

            List<Shipment> shipments = new List<Shipment>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                shipments.Add(MapShipment(reader));
            }

            return shipments;
        }

        // Update shipment details
        public async Task<bool> UpdateAsync(
            Shipment shipment,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                UPDATE Shipments
                SET TrackingNumber = @TrackingNumber,
                    CarrierId = @CarrierId,
                    OriginHubId = @OriginHubId,
                    DestinationHubId = @DestinationHubId,
                    DispatchTime = @DispatchTime,
                    ETA = @ETA,
                    DeliveredAt = @DeliveredAt,
                    Status = @Status
                WHERE ShipmentId = @ShipmentId;";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ShipmentId", shipment.ShipmentId);

            command.Parameters.AddWithValue(
                "@TrackingNumber", shipment.TrackingNumber);

            command.Parameters.AddWithValue(
                "@CarrierId", shipment.CarrierId);

            command.Parameters.AddWithValue(
                "@OriginHubId", shipment.OriginHubId);

            command.Parameters.AddWithValue(
                "@DestinationHubId", shipment.DestinationHubId);

            command.Parameters.AddWithValue(
                "@DispatchTime",
                (object?)shipment.DispatchTime ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@ETA", shipment.ETA);

            command.Parameters.AddWithValue(
                "@DeliveredAt",
                (object?)shipment.DeliveredAt ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@Status", shipment.Status);

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        // Common method to map database records to Shipment objects
        private Shipment MapShipment(SqlDataReader reader)
        {
            return new Shipment
            {
                ShipmentId = reader.GetInt32(0),
                TrackingNumber = reader.GetString(1),
                CarrierId = reader.GetInt32(2),
                OriginHubId = reader.GetInt32(3),
                DestinationHubId = reader.GetInt32(4),
                CreatedAt = reader.GetDateTime(5),
                DispatchTime = reader.IsDBNull(6)
                    ? null
                    : reader.GetDateTime(6),
                ETA = reader.GetDateTime(7),
                DeliveredAt = reader.IsDBNull(8)
                    ? null
                    : reader.GetDateTime(8),
                Status = reader.GetString(9)
            };
        }


        public async Task<bool> MarkAsDeliveredAsync(
            int shipmentId,
            DateTime deliveredAt,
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
                string query = @"
            UPDATE Shipments
            SET Status = @Status,
                DeliveredAt = @DeliveredAt
            WHERE ShipmentId = @ShipmentId
              AND Status = @CurrentStatus";

                await using SqlCommand command =
                    new SqlCommand(query, connection, transaction);

                command.Parameters.AddWithValue("@Status", "Delivered");
                command.Parameters.AddWithValue("@DeliveredAt", deliveredAt);
                command.Parameters.AddWithValue("@ShipmentId", shipmentId);
                command.Parameters.AddWithValue(
                    "@CurrentStatus", "OutForDelivery");

                int rowsAffected =
                    await command.ExecuteNonQueryAsync(cancellationToken);

                if (rowsAffected == 0)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                    return false;
                }

                await transaction.CommitAsync(cancellationToken);

                return true;
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        }

        public async Task<IReadOnlyList<Shipment>> GetOverdueShipmentsAsync(
            DateTime currentTime,
            CancellationToken cancellationToken = default)
        {
            List<Shipment> shipments = new List<Shipment>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(cancellationToken);

            string query = @"
        SELECT ShipmentId, TrackingNumber, CarrierId,
               OriginHubId, DestinationHubId, CreatedAt,
               DispatchTime, ETA, DeliveredAt, Status
        FROM Shipments
        WHERE ETA < DATEADD(HOUR, -24, @CurrentTime)
          AND Status <> 'Delivered'
        ORDER BY ETA";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CurrentTime", currentTime);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                shipments.Add(MapShipment(reader));
            }

            return shipments;
        }


        public async Task<IReadOnlyList<int>> GetOrderIdsByShipmentIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            List<int> orderIds = new List<int>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            const string query = @"
        SELECT OrderId
        FROM ShipmentOrders
        WHERE ShipmentId = @ShipmentId
        ORDER BY OrderId;";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ShipmentId", shipmentId);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                orderIds.Add(reader.GetInt32(0));
            }

            return orderIds;
        }


    }
}
