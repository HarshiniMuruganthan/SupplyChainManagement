
using Microsoft.Data.SqlClient;
using SupplyChain.Dao;
using SupplyChain.Entity;
using SupplyChain.Util;

namespace SupplyChain.Database
{
    public class ExceptionCaseDatabaseService : IExceptionCaseDao
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ExceptionCaseDatabaseService(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<int> OpenIfNotExistsAsync(
            ExceptionCase exceptionCase,
            CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SET XACT_ABORT ON;

                BEGIN TRANSACTION;

                DECLARE @ExceptionId INT;

                SELECT @ExceptionId = ExceptionId
                FROM ExceptionCases WITH (UPDLOCK, HOLDLOCK)
                WHERE ShipmentId = @ShipmentId
                  AND ExceptionType = @ExceptionType
                  AND Status = 'Open';

                IF @ExceptionId IS NULL
                BEGIN
                    INSERT INTO ExceptionCases
                    (ShipmentId, ExceptionType, Description, OpenedAt, Status)
                    VALUES
                    (@ShipmentId, @ExceptionType, @Description, @OpenedAt, 'Open');

                    SET @ExceptionId = SCOPE_IDENTITY();
                END;

                COMMIT TRANSACTION;

                SELECT @ExceptionId;";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@ShipmentId", exceptionCase.ShipmentId);

            command.Parameters.AddWithValue(
                "@ExceptionType", exceptionCase.ExceptionType);

            command.Parameters.AddWithValue(
                "@Description",
                (object?)exceptionCase.Description ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@OpenedAt", exceptionCase.OpenedAt);

            object? result =
                await command.ExecuteScalarAsync(cancellationToken);

            return Convert.ToInt32(result);
        }

        public async Task<ExceptionCase?> GetByIdAsync(
            int exceptionId,
            CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT ExceptionId, ShipmentId, ExceptionType,
                       Description, OpenedAt, ResolvedAt, Status
                FROM ExceptionCases
                WHERE ExceptionId = @ExceptionId";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ExceptionId", exceptionId);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return MapException(reader);
        }

        public async Task<IReadOnlyList<ExceptionCase>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            List<ExceptionCase> exceptions = new List<ExceptionCase>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT ExceptionId, ShipmentId, ExceptionType,
                       Description, OpenedAt, ResolvedAt, Status
                FROM ExceptionCases
                ORDER BY OpenedAt DESC";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                exceptions.Add(MapException(reader));
            }

            return exceptions;
        }

        public async Task<IReadOnlyList<ExceptionCase>> GetByShipmentIdAsync(
            int shipmentId,
            CancellationToken cancellationToken = default)
        {
            List<ExceptionCase> exceptions = new List<ExceptionCase>();

            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                SELECT ExceptionId, ShipmentId, ExceptionType,
                       Description, OpenedAt, ResolvedAt, Status
                FROM ExceptionCases
                WHERE ShipmentId = @ShipmentId
                ORDER BY OpenedAt DESC";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ShipmentId", shipmentId);

            await using SqlDataReader reader =
                await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                exceptions.Add(MapException(reader));
            }

            return exceptions;
        }

        public async Task<bool> ResolveAsync(
            int exceptionId,
            DateTime resolvedAt,
            CancellationToken cancellationToken = default)
        {
            await using SqlConnection connection =
                await _connectionFactory.CreateOpenConnectionAsync(
                    cancellationToken);

            string query = @"
                UPDATE ExceptionCases
                SET Status = 'Resolved',
                    ResolvedAt = @ResolvedAt
                WHERE ExceptionId = @ExceptionId
                  AND Status = 'Open'";

            await using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ExceptionId", exceptionId);
            command.Parameters.AddWithValue("@ResolvedAt", resolvedAt);

            int rowsAffected =
                await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffected > 0;
        }

        private static ExceptionCase MapException(SqlDataReader reader)
        {
            return new ExceptionCase
            {
                ExceptionId = reader.GetInt32(0),
                ShipmentId = reader.GetInt32(1),
                ExceptionType = reader.GetString(2),
                Description = reader.IsDBNull(3)
                    ? null
                    : reader.GetString(3),
                OpenedAt = reader.GetDateTime(4),
                ResolvedAt = reader.IsDBNull(5)
                    ? null
                    : reader.GetDateTime(5),
                Status = reader.GetString(6)
            };
        }
    }
}
