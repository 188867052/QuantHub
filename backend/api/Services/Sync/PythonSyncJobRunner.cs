using System.Diagnostics;
using System.Text.Json;
using QuantHub.Api.Models;

namespace QuantHub.Api.Services.Sync;

/// <summary>
/// Hosts a Python sync task: starts the interpreter, passes configuration through
/// environment variables (so secrets never appear in a command line), bridges the
/// script's JSON-lines stdout into <c>SyncRunLogs</c>, and enforces timeout/cancellation.
/// The returned value is the <c>rows</c> count from the script's final result line.
/// </summary>
public sealed class PythonSyncJobRunner
{
    private const int DefaultTimeoutSeconds = 1800;

    private readonly ILogger<PythonSyncJobRunner> _logger;

    public PythonSyncJobRunner(ILogger<PythonSyncJobRunner> logger) => _logger = logger;

    public async Task<int> RunAsync(
        string scriptFile,
        IReadOnlyDictionary<string, string> environment,
        SyncRunContext ctx,
        CancellationToken cancellationToken)
    {
        var script = ResolveScript(scriptFile);
        var interpreter = ResolveInterpreter();
        var timeoutSeconds = ResolveTimeoutSeconds();

        var start = new ProcessStartInfo(interpreter)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.GetDirectoryName(script) ?? AppContext.BaseDirectory
        };
        start.ArgumentList.Add(script);
        foreach (var (key, value) in environment)
            start.Environment[key] = value;
        start.Environment["PYTHONUNBUFFERED"] = "1";
        start.Environment["PYTHONDONTWRITEBYTECODE"] = "1";
        start.Environment["PYTHONUTF8"] = "1";

        using var process = Process.Start(start)
            ?? throw new InvalidOperationException($"无法启动 Python 解释器：{interpreter}");

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        var tail = new List<string>();
        var pending = new List<(string Level, string Message)>();
        var rows = 0;
        var sawResult = false;

        var stdoutTask = ReadStdoutAsync(process.StandardOutput, pending, tail, line =>
        {
            sawResult = true;
            rows = line;
        });
        var stderrTask = ReadStderrAsync(process.StandardError, tail);

        try
        {
            await process.WaitForExitAsync(timeoutCts.Token);
            await Task.WhenAll(stdoutTask, stderrTask);
        }
        catch (OperationCanceledException)
        {
            if (!process.HasExited)
            {
                try { process.Kill(entireProcessTree: true); }
                catch (Exception ex) { _logger.LogWarning(ex, "终止 Python 同步进程失败。"); }
            }
            if (cancellationToken.IsCancellationRequested) throw;
            throw new InvalidOperationException($"Python 同步任务超时（{timeoutSeconds}s），进程已被终止。");
        }

        // Persist script logs only after the process exits: the Python task writes to
        // the same SQL Server database, and concurrent EF writes would contend on locks.
        await FlushLogsAsync(ctx, pending);
        if (tail.Count > 0)
            await ctx.WarnAsync("Python stderr：" + string.Join(" | ", tail.TakeLast(3)));

        var exit = process.ExitCode;
        _logger.LogInformation("Python sync script {Script} exited with {ExitCode}, rows={Rows}", scriptFile, exit, rows);

        if (exit != 0)
        {
            var reason = tail.Count > 0 ? string.Join(" | ", tail.TakeLast(3)) : "无 stderr 输出";
            throw new InvalidOperationException($"Python 同步脚本退出码 {exit}：{reason}");
        }
        if (!sawResult)
            throw new InvalidOperationException("Python 同步脚本正常退出但未输出 result 行，任务视为失败。");

        return rows;
    }

    private static async Task ReadStdoutAsync(
        StreamReader reader, List<(string Level, string Message)> pending,
        List<string> tail, Action<int> onResult)
    {
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            if (line.Length == 0) continue;
            try
            {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                if (root.TryGetProperty("event", out var ev)
                    && string.Equals(ev.GetString(), "result", StringComparison.OrdinalIgnoreCase))
                {
                    onResult(root.TryGetProperty("rows", out var r) && r.TryGetInt32(out var n) ? n : 0);
                    continue;
                }

                var message = root.TryGetProperty("message", out var m) ? m.GetString() ?? line : line;
                var defaultLevel = SyncLogLevel.INFO.ToString();
                var level = root.TryGetProperty("level", out var l) ? l.GetString() ?? defaultLevel : defaultLevel;
                if (level.Equals(SyncLogLevel.ERROR.ToString(), StringComparison.OrdinalIgnoreCase)) KeepTail(tail, message);
                if (pending.Count < 500) pending.Add((level, message));
            }
            catch (JsonException)
            {
                if (pending.Count < 500) pending.Add((SyncLogLevel.INFO.ToString(), line));
            }
        }
    }

    private static async Task FlushLogsAsync(SyncRunContext ctx, IReadOnlyList<(string Level, string Message)> pending)
    {
        foreach (var (level, message) in pending)
        {
            switch (level.ToUpperInvariant())
            {
                case nameof(SyncLogLevel.WARN): await ctx.WarnAsync(message); break;
                case nameof(SyncLogLevel.ERROR): await ctx.ErrorAsync(message); break;
                default: await ctx.InfoAsync(message); break;
            }
        }
    }

    private static async Task ReadStderrAsync(StreamReader reader, List<string> tail)
    {
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            if (line.Trim().Length == 0) continue;
            KeepTail(tail, line);
        }
    }

    private static void KeepTail(List<string> tail, string line)
    {
        if (line.Length > 800) line = line[..800];
        tail.Add(line);
        if (tail.Count > 20) tail.RemoveAt(0);
    }

    private static string ResolveScript(string scriptFile)
    {
        var dir = Environment.GetEnvironmentVariable("SYNC_PYTHON_DIR");
        if (string.IsNullOrWhiteSpace(dir))
            dir = Path.Combine(AppContext.BaseDirectory, "python");
        var script = Path.Combine(dir, scriptFile);
        if (!File.Exists(script))
            throw new InvalidOperationException(
                $"未找到 Python 同步脚本：{script}。请确认发布包包含 python/ 目录，或设置 SYNC_PYTHON_DIR。");
        return script;
    }

    private static string ResolveInterpreter()
    {
        var configured = Environment.GetEnvironmentVariable("SYNC_PYTHON_BIN");
        return string.IsNullOrWhiteSpace(configured)
            ? (OperatingSystem.IsWindows() ? "python" : "python3")
            : configured.Trim();
    }

    private static int ResolveTimeoutSeconds()
    {
        var raw = Environment.GetEnvironmentVariable("SYNC_PYTHON_TIMEOUT_SECONDS");
        return int.TryParse(raw, out var seconds) && seconds > 0 ? Math.Min(seconds, 7200) : DefaultTimeoutSeconds;
    }
}
