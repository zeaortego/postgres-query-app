using Npgsql;
using PostgresQueryApi.DTOs;
using PostgresQueryApi.Models;
using System.Diagnostics;

namespace PostgresQueryApi.Services;

public interface IPostgresQueryService
{
    Task<QueryResultDto> ExecuteAsync(ConnectionProfile profile, string decryptedPassword, string query, int maxRows);
    Task<(bool Success, string? Error)> TestConnectionAsync(ConnectionProfile profile, string decryptedPassword);
}

public class PostgresQueryService : IPostgresQueryService
{
    private readonly IQueryValidator _validator;

    public PostgresQueryService(IQueryValidator validator)
    {
        _validator = validator;
    }

    private static string BuildConnectionString(ConnectionProfile profile, string password) =>
        new NpgsqlConnectionStringBuilder
        {
            Host = profile.Host,
            Port = profile.Port,
            Database = profile.Database,
            Username = profile.Username,
            Password = password,
            SslMode = profile.UseSsl ? SslMode.Require : SslMode.Disable,
            Timeout = 10,
            CommandTimeout = 30,
        }.ToString();

    public async Task<(bool Success, string? Error)> TestConnectionAsync(ConnectionProfile profile, string decryptedPassword)
    {
        try
        {
            await using var conn = new NpgsqlConnection(BuildConnectionString(profile, decryptedPassword));
            await conn.OpenAsync();
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public async Task<QueryResultDto> ExecuteAsync(ConnectionProfile profile, string decryptedPassword, string query, int maxRows)
    {
        var (isValid, validationError) = _validator.Validate(query);
        if (!isValid)
        {
            return new QueryResultDto { Success = false, Error = validationError };
        }

        var sw = Stopwatch.StartNew();
        var result = new QueryResultDto { Success = true };

        try
        {
            await using var conn = new NpgsqlConnection(BuildConnectionString(profile, decryptedPassword));
            await conn.OpenAsync();

            // Defensa en profundidad: abrimos una transacción explícitamente
            // READ ONLY. Aunque la query pasara el validador, Postgres rechaza
            // cualquier intento de escritura dentro de esta transacción.
            await using var tx = await conn.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);
            await using (var setReadOnly = new NpgsqlCommand("SET TRANSACTION READ ONLY;", conn, tx))
            {
                await setReadOnly.ExecuteNonQueryAsync();
            }

            await using var cmd = new NpgsqlCommand(query, conn, tx) { CommandTimeout = 30 };
            var reader = await cmd.ExecuteReaderAsync();

            for (int i = 0; i < reader.FieldCount; i++)
                result.Columns.Add(reader.GetName(i));

            int count = 0;
            while (await reader.ReadAsync() && count < maxRows)
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    row[reader.GetName(i)] = value;
                }
                result.Rows.Add(row);
                count++;
            }

            result.RowCount = count;
            await reader.DisposeAsync();
            await tx.RollbackAsync(); 
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Error = ex.Message;
        }
        finally
        {
            sw.Stop();
            result.ElapsedMs = sw.ElapsedMilliseconds;
        }

        return result;
    }
}
