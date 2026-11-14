using System.Reflection;
using Dapper;
using Npgsql;

namespace BidService;

public static class DatabaseInitializer
{
    private const string DuplicateDatabase = "42P04";

    public static async Task EnsureAsync(string connectionString)
    {
        var target = new NpgsqlConnectionStringBuilder(connectionString);
        await EnsureDatabaseAsync(target);
        await ApplySchemaAsync(connectionString);
    }

    private static async Task EnsureDatabaseAsync(NpgsqlConnectionStringBuilder target)
    {
        var database = target.Database ?? throw new InvalidOperationException("Connection string has no Database");
        var admin = new NpgsqlConnectionStringBuilder(target.ConnectionString) { Database = "postgres", Pooling = false };

        await using var connection = new NpgsqlConnection(admin.ConnectionString);
        await connection.OpenAsync();

        var exists = await connection.ExecuteScalarAsync<bool>(
            "SELECT EXISTS (SELECT 1 FROM pg_database WHERE datname = @database)", new { database });
        if (exists) return;

        try
        {
            await connection.ExecuteAsync($"CREATE DATABASE \"{database.Replace("\"", "\"\"")}\"");
        }
        catch (PostgresException e) when (e.SqlState == DuplicateDatabase)
        {
        }
    }

    private static async Task ApplySchemaAsync(string connectionString)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith("schema.sql"));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(name)!);
        var sql = await reader.ReadToEndAsync();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await connection.ExecuteAsync("SELECT pg_advisory_xact_lock(727001)", transaction: transaction);
        await connection.ExecuteAsync(sql, transaction: transaction);
        await transaction.CommitAsync();
    }
}
