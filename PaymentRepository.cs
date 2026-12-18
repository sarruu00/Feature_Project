using log4net;
using Microsoft.Data.SqlClient;

namespace PaymentFileProcessor;

public sealed class PaymentRepository
{
    private static readonly ILog Logger = LoggerHelper.GetLogger<PaymentRepository>();
    private readonly string _connectionString;

    public PaymentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<bool> PaymentExistsAsync(string paymentId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.Payments
            WHERE PaymentId = @PaymentId;
            """;

        Logger.Debug($"DB check started. paymentId={paymentId}");

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PaymentId", paymentId);

        var count = (int)await command.ExecuteScalarAsync();

        Logger.Debug($"DB check completed. paymentId={paymentId}, exists={count > 0}");
        return count > 0;
    }

    public async Task UpdateStatusAsync(
        string paymentId,
        string status,
        string? errorField,
        string? errorMessage)
    {
        const string sql = """
            UPDATE dbo.Payments
            SET Status = @Status,
                ErrorField = @ErrorField,
                ErrorMessage = @ErrorMessage,
                UpdatedAt = SYSUTCDATETIME()
            WHERE PaymentId = @PaymentId;
            """;

        Logger.Debug($"DB status update started. paymentId={paymentId}, status={status}, errorField={errorField ?? "NULL"}");

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PaymentId", paymentId);
        command.Parameters.AddWithValue("@Status", status);
        command.Parameters.AddWithValue("@ErrorField", (object?)errorField ?? DBNull.Value);
        command.Parameters.AddWithValue("@ErrorMessage", (object?)errorMessage ?? DBNull.Value);

        var rows = await command.ExecuteNonQueryAsync();

        Logger.Info($"DB status update completed. paymentId={paymentId}, status={status}, rowsAffected={rows}");
    }
}
