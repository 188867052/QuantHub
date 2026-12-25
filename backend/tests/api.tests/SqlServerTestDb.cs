using Microsoft.Data.SqlClient;

namespace QuantHub.Api.Tests;

/// <summary>
/// Creates an isolated SQL Server database for each test so the suite never
/// shares mutable state between tests.
/// </summary>
internal static class SqlServerTestDb
{
    private const string MasterConnectionString =
        "Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30";

    public static string ConnectionString(string database) =>
        $"Server=localhost;Database={database};Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30";

    public static TestDatabase Create() => new(CreateDatabase());

    public static string CreateDatabase()
    {
        var name = "qdctest_" + Guid.NewGuid().ToString("N")[..12];
        using var connection = new SqlConnection(MasterConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE [{name}];";
        command.ExecuteNonQuery();
        return name;
    }

    public static void DropDatabase(string database)
    {
        using var connection = new SqlConnection(MasterConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            $"IF DB_ID(N'{database}') IS NOT NULL BEGIN " +
            $"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
            $"DROP DATABASE [{database}]; END;";
        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqlException)
        {
            // Best-effort cleanup; a lingering connection will be cleaned up on next run.
        }
    }

    public static async Task ExecuteAsync(SqlConnection connection, string sql, CancellationToken ct = default)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(ct);
    }
}

internal sealed class TestDatabase : IDisposable
{
    public TestDatabase(string name) => Name = name;

    public string Name { get; }

    public string ConnectionString => SqlServerTestDb.ConnectionString(Name);

    public SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public void Dispose() => SqlServerTestDb.DropDatabase(Name);
}
