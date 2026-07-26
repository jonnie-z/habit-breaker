using System.Diagnostics;

namespace HabitBreaker.Core.Tests;

public sealed class ConsoleAppProcess : IAsyncDisposable
{
    private bool _started;
    private bool _disposed;

    public Process Process { get; }

    public ConsoleAppProcess(string connectionString)
    {

        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = "HabitBreaker.ConsoleApp.dll",
            WorkingDirectory = GetConsoleOutputDirectory(),
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.Environment["DOTNET_ENVIRONMENT"] = "Testing";

        startInfo.Environment["ConnectionStrings__HabitBreaker"] = connectionString;

        Process = new Process
        {
            StartInfo = startInfo
        };
    }

    public void Start()
    {
        if (_started)
        {
            throw new InvalidOperationException(
                "The console application has already been started.");
        }

        bool started = Process.Start();

        if (!started)
        {
            throw new InvalidOperationException(
                "The console application process could not be started.");
        }

        _started = true;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            if (_started && !Process.HasExited)
            {
                Process.Kill(entireProcessTree: true);
                await Process.WaitForExitAsync();
            }
        }
        finally
        {
            Process.Dispose();
        }
    }

    private static string GetConsoleOutputDirectory()
    {
        // Replace with your actual console output-path resolution.
        return Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "../../../../HabitBreaker.Core.Tests/bin/Debug/net10.0"));
    }

    public static string CreateTemporaryDatabasePath()
    {
        return Path.Combine(
            Path.GetTempPath(),
            "hbt",
            $"habit-breaker-test-{Guid.NewGuid():N}.db");
    }
}
