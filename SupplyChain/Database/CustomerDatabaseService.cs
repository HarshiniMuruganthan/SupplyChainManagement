
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;
using System.Data;

namespace SupplyChain.Database
{
    public class CustomerDatabaseService : ICustomerDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CustomerDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> AddAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                INSERT INTO Customers
                (CustomerName, Phone, Email, Address)
                OUTPUT INSERTED.CustomerId
                VALUES
                (@Name, @Phone, @Email, @Address)";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@Name", SqlDbType.VarChar, 100)
                .Value = customer.CustomerName;

            command.Parameters.Add("@Phone", SqlDbType.VarChar, 15)
                .Value = customer.Phone;

            command.Parameters.Add("@Email", SqlDbType.VarChar, 100)
                .Value = customer.Email;

            command.Parameters.Add("@Address", SqlDbType.VarChar, 250)
                .Value = customer.Address;

            object? result =
                await command.ExecuteScalarAsync(cancellationToken);

            return Convert.ToInt32(result);
        }

        public async Task<Customer?> GetByIdAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT CustomerId, CustomerName, Phone, Email, Address
                FROM Customers
                WHERE CustomerId = @CustomerId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CustomerId", SqlDbType.Int)
                .Value = customerId;

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (await reader.ReadAsync(cancellationToken))
            {
                return new Customer
                {
                    CustomerId = reader.GetInt32(0),
                    CustomerName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.GetString(3),
                    Address = reader.GetString(4)
                };
            }

            return null;
        }

        public async Task<IReadOnlyList<Customer>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                SELECT CustomerId, CustomerName, Phone, Email, Address
                FROM Customers
                ORDER BY CustomerId";

            List<Customer> customers = new List<Customer>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                customers.Add(new Customer
                {
                    CustomerId = reader.GetInt32(0),
                    CustomerName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.GetString(3),
                    Address = reader.GetString(4)
                });
            }

            return customers.AsReadOnly();
        }

        public async Task<bool> UpdateAsync(
            Customer customer,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                UPDATE Customers
                SET CustomerName = @Name,
                    Phone = @Phone,
                    Email = @Email,
                    Address = @Address
                WHERE CustomerId = @CustomerId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CustomerId", SqlDbType.Int)
                .Value = customer.CustomerId;

            command.Parameters.Add("@Name", SqlDbType.VarChar, 100)
                .Value = customer.CustomerName;

            command.Parameters.Add("@Phone", SqlDbType.VarChar, 15)
                .Value = customer.Phone;

            command.Parameters.Add("@Email", SqlDbType.VarChar, 100)
                .Value = customer.Email;

            command.Parameters.Add("@Address", SqlDbType.VarChar, 250)
                .Value = customer.Address;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(
            int customerId,
            CancellationToken cancellationToken = default)
        {
            const string query = @"
                DELETE FROM Customers
                WHERE CustomerId = @CustomerId";

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@CustomerId", SqlDbType.Int)
                .Value = customerId;

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }
    }
}
