namespace HabitBreaker.Core.Tests;

public sealed class TemporaryConsoleDatabase : IDisposable
{
    private bool _disposed;

    public string Path { get; }

    public string ConnectionString =>
        $"Data Source={Path}";

    public TemporaryConsoleDatabase()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "hbt",
            $"habit-breaker-test-{Guid.NewGuid():N}.db");
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        DeleteIfPresent(Path);
        DeleteIfPresent(Path + "-shm");
        DeleteIfPresent(Path + "-wal");
    }

    private static void DeleteIfPresent(string path)
    {
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
