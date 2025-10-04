using Microsoft.Extensions.Options;

namespace EmployeeManagement.Services;

public class AuditLogOptions
{
    public string LogDirectory { get; set; } = "App_Data";
    public string LogFileName { get; set; } = "audit.log";
}

public interface IAuditLogger
{
    Task LogInfoAsync(string message, CancellationToken cancellationToken = default);
    Task LogErrorAsync(string message, Exception? ex = null, CancellationToken cancellationToken = default);
}

public class AuditLogger : IAuditLogger
{
    private readonly string _filePath;

    public AuditLogger(IOptions<AuditLogOptions> options)
    {
        var logDirectory = options.Value.LogDirectory;
        var logFile = options.Value.LogFileName;
        Directory.CreateDirectory(logDirectory);
        _filePath = Path.Combine(logDirectory, logFile);
    }

    public Task LogInfoAsync(string message, CancellationToken cancellationToken = default)
    {
        return AppendLineAsync($"{DateTime.Now:dd-MMM-yyyy HH:mm} | Information | {message}", cancellationToken);
    }

    public Task LogErrorAsync(string message, Exception? ex = null, CancellationToken cancellationToken = default)
    {
        var finalMessage = ex is null
            ? $"{DateTime.Now:dd-MMM-yyyy HH:mm} | Error | {message}"
            : $"{DateTime.Now:dd-MMM-yyyy HH:mm} | Error | {message} | Exception: {ex.Message}";
        return AppendLineAsync(finalMessage, cancellationToken);
    }

    private async Task AppendLineAsync(string line, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(_filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
        await using var writer = new StreamWriter(stream);
        await writer.WriteLineAsync(line.AsMemory(), cancellationToken);
    }
}
