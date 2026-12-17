
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace SupplyChain.Util
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");
        }

        public async Task<SqlConnection> CreateOpenConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            SqlConnection connection = new SqlConnection(_connectionString);

            try
            {
                await connection.OpenAsync(cancellationToken);

                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}
