using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace QdcData.Api.Data;

public static class DatabaseScriptRunner
{
    public static async Task ApplyAsync(
        AppDbContext db,
        string provider,
        string scriptsRoot,
        CancellationToken cancellationToken = default)
    {
        var providerDirectory = provider.ToLowerInvariant() switch
        {
            "sqlite" => "sqlite",
            "sqlserver" => "sqlserver",
            _ => throw new InvalidOperationException($"Unsupported database script provider '{provider}'.")
        };
        var providerRoot = Path.Combine(scriptsRoot, providerDirectory);
        var onceDirectory = Path.Combine(providerRoot, "once");
        var initDirectory = Path.Combine(providerRoot, "init");
        var logScript = Path.Combine(onceDirectory, "000_create_script_log.sql");

        if (!File.Exists(logScript) || !Directory.Exists(initDirectory))
            throw new DirectoryNotFoundException($"Database scripts are missing from '{providerRoot}'.");

        var connection = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            if (!await ScriptLogExistsAsync(connection, cancellationToken))
                await ExecuteScriptAsync(connection, logScript, null, cancellationToken);

            var appliedScripts = await ReadScriptsAsync(connection, cancellationToken);
            foreach (var script in Directory.EnumerateFiles(onceDirectory, "*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
            {
                var name = Path.GetFileName(script);
                if (appliedScripts.Contains(name))
                    continue;

                await ExecuteScriptAsync(connection, script, name, cancellationToken);
            }

            foreach (var script in Directory.EnumerateFiles(initDirectory, "*.sql").OrderBy(Path.GetFileName, StringComparer.Ordinal))
                await ExecuteScriptAsync(connection, script, null, cancellationToken);
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    private static async Task<bool> ScriptLogExistsAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = connection.GetType().Name.Contains("Sqlite", StringComparison.OrdinalIgnoreCase)
            ? "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'QdcDataScriptLog';"
            : "SELECT CASE WHEN OBJECT_ID(N'[dbo].[QdcDataScriptLog]', N'U') IS NULL THEN 0 ELSE 1 END;";
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
    }

    private static async Task<HashSet<string>> ReadScriptsAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT [ScriptName] FROM [QdcDataScriptLog];";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var scripts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        while (await reader.ReadAsync(cancellationToken))
            scripts.Add(reader.GetString(0));
        return scripts;
    }

    private static async Task ExecuteScriptAsync(
        DbConnection connection,
        string scriptPath,
        string? appliedScriptName,
        CancellationToken cancellationToken)
    {
        var script = await File.ReadAllTextAsync(scriptPath, cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = script;
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            if (appliedScriptName is not null)
            {
                await using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = "INSERT INTO [QdcDataScriptLog] ([ScriptName]) VALUES (@ScriptName);";
                var parameter = command.CreateParameter();
                parameter.ParameterName = "@ScriptName";
                parameter.Value = appliedScriptName;
                command.Parameters.Add(parameter);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
