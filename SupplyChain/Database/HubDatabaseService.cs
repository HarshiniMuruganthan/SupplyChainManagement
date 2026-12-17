
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;
using System.Data;

namespace SupplyChain.Database
{
    public class HubDatabaseService : IHubDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public HubDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> AddAsync(
            Hub hub,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                INSERT INTO Hubs
                (HubName, Location)
                OUTPUT INSERTED.HubId
                VALUES
                (@HubName, @Location)";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@HubName", SqlDbType.VarChar, 100)
                .Value = hub.HubName;

            command.Parameters.Add("@Location", SqlDbType.VarChar, 200)
                .Value = hub.Location;

            object? result =
                await command.ExecuteScalarAsync(cancellationToken);

            return Convert.ToInt32(result);
        }

        public async Task<Hub?> GetByIdAsync(
            int hubId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT HubId, HubName, Location
                FROM Hubs
                WHERE HubId = @HubId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@HubId", SqlDbType.Int)
                .Value = hubId;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new Hub
                {
                    HubId = reader.GetInt32(0),
                    HubName = reader.GetString(1),
                    Location = reader.GetString(2)
                };
            }

            return null;
        }

        public async Task<IReadOnlyList<Hub>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT HubId, HubName, Location
                FROM Hubs
                ORDER BY HubId";

            List<Hub> hubs = new List<Hub>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                hubs.Add(new Hub
                {
                    HubId = reader.GetInt32(0),
                    HubName = reader.GetString(1),
                    Location = reader.GetString(2)
                });
            }

            return hubs.AsReadOnly();
        }

        public async Task<bool> UpdateAsync(
            Hub hub,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                UPDATE Hubs
                SET HubName = @HubName,
                    Location = @Location
                WHERE HubId = @HubId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@HubId", SqlDbType.Int)
                .Value = hub.HubId;

            command.Parameters.Add("@HubName", SqlDbType.VarChar, 100)
                .Value = hub.HubName;

            command.Parameters.Add("@Location", SqlDbType.VarChar, 200)
                .Value = hub.Location;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(
            int hubId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                DELETE FROM Hubs
                WHERE HubId = @HubId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@HubId", SqlDbType.Int)
                .Value = hubId;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }
    }
}
