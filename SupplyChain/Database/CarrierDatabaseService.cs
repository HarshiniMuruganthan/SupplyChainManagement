
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;
using System.Data;

namespace SupplyChain.Database
{
    public class CarrierDatabaseService : ICarrierDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CarrierDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> AddAsync(
            Carrier carrier,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                INSERT INTO Carriers
                (CarrierName, ContactNumber, FragileCertified)
                OUTPUT INSERTED.CarrierId
                VALUES
                (@CarrierName, @ContactNumber, @FragileCertified)";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CarrierName", SqlDbType.VarChar, 100)
                .Value = carrier.CarrierName;

            command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 15)
                .Value = carrier.ContactNumber;

            command.Parameters.Add("@FragileCertified", SqlDbType.Bit)
                .Value = carrier.FragileCertified;

            object? result =
                await command.ExecuteScalarAsync(cancellationToken);

            return Convert.ToInt32(result);
        }

        public async Task<Carrier?> GetByIdAsync(
            int carrierId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT CarrierId, CarrierName, ContactNumber,
                       FragileCertified
                FROM Carriers
                WHERE CarrierId = @CarrierId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CarrierId", SqlDbType.Int)
                .Value = carrierId;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new Carrier
                {
                    CarrierId = reader.GetInt32(0),
                    CarrierName = reader.GetString(1),
                    ContactNumber = reader.GetString(2),
                    FragileCertified = reader.GetBoolean(3)
                };
            }

            return null;
        }

        public async Task<IReadOnlyList<Carrier>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT CarrierId, CarrierName, ContactNumber,
                       FragileCertified
                FROM Carriers
                ORDER BY CarrierId";

            List<Carrier> carriers = new List<Carrier>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                carriers.Add(new Carrier
                {
                    CarrierId = reader.GetInt32(0),
                    CarrierName = reader.GetString(1),
                    ContactNumber = reader.GetString(2),
                    FragileCertified = reader.GetBoolean(3)
                });
            }

            return carriers.AsReadOnly();
        }

        public async Task<bool> UpdateAsync(
            Carrier carrier,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                UPDATE Carriers
                SET CarrierName = @CarrierName,
                    ContactNumber = @ContactNumber,
                    FragileCertified = @FragileCertified
                WHERE CarrierId = @CarrierId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CarrierId", SqlDbType.Int)
                .Value = carrier.CarrierId;

            command.Parameters.Add("@CarrierName", SqlDbType.VarChar, 100)
                .Value = carrier.CarrierName;

            command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 15)
                .Value = carrier.ContactNumber;

            command.Parameters.Add("@FragileCertified", SqlDbType.Bit)
                .Value = carrier.FragileCertified;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(
            int carrierId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                DELETE FROM Carriers
                WHERE CarrierId = @CarrierId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CarrierId", SqlDbType.Int)
                .Value = carrierId;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }
    }
}
