
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;

namespace SupplyChain.Database
{
    public class OrderDatabaseService : IOrderDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public OrderDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Add a new order
        public async Task<int> AddAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                INSERT INTO Orders
                (CustomerId, OrderDate, Weight, IsFragile, FreightCharge)
                OUTPUT INSERTED.OrderId
                VALUES
                (@CustomerId, @OrderDate, @Weight, @IsFragile, @FreightCharge);";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@CustomerId", order.CustomerId);

            command.Parameters.AddWithValue(
                "@OrderDate", order.OrderDate);

            command.Parameters.AddWithValue(
                "@Weight", order.Weight);

            command.Parameters.AddWithValue(
                "@IsFragile", order.IsFragile);

            command.Parameters.AddWithValue(
                "@FreightCharge", order.FreightCharge);

            object? result =
                await command.ExecuteScalarAsync(cancellationToken);

            return Convert.ToInt32(result);
        }

        // Get an order by ID
        public async Task<Order?> GetByIdAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT OrderId, CustomerId, OrderDate,
                       Weight, IsFragile, FreightCharge
                FROM Orders
                WHERE OrderId = @OrderId;";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderId", orderId);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new Order
                {
                    OrderId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    OrderDate = reader.GetDateTime(2),
                    Weight = reader.GetDecimal(3),
                    IsFragile = reader.GetBoolean(4),
                    FreightCharge = reader.GetDecimal(5)
                };
            }

            return null;
        }

        // Get all orders
        public async Task<IReadOnlyList<Order>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT OrderId, CustomerId, OrderDate,
                       Weight, IsFragile, FreightCharge
                FROM Orders
                ORDER BY OrderId;";

            List<Order> orders = new List<Order>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                Order order = new Order
                {
                    OrderId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    OrderDate = reader.GetDateTime(2),
                    Weight = reader.GetDecimal(3),
                    IsFragile = reader.GetBoolean(4),
                    FreightCharge = reader.GetDecimal(5)
                };

                orders.Add(order);
            }

            return orders;
        }

        // Update an order
        public async Task<bool> UpdateAsync(
            Order order,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                UPDATE Orders
                SET CustomerId = @CustomerId,
                    OrderDate = @OrderDate,
                    Weight = @Weight,
                    IsFragile = @IsFragile,
                    FreightCharge = @FreightCharge
                WHERE OrderId = @OrderId;";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@OrderId", order.OrderId);

            command.Parameters.AddWithValue(
                "@CustomerId", order.CustomerId);

            command.Parameters.AddWithValue(
                "@OrderDate", order.OrderDate);

            command.Parameters.AddWithValue(
                "@Weight", order.Weight);

            command.Parameters.AddWithValue(
                "@IsFragile", order.IsFragile);

            command.Parameters.AddWithValue(
                "@FreightCharge", order.FreightCharge);

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        // Delete an order
        public async Task<bool> DeleteAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                DELETE FROM Orders
                WHERE OrderId = @OrderId;";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@OrderId", orderId);

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }
    }
}
