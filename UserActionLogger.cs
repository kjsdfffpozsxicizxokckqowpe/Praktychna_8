using System.Text;

sealed class UserActionLogger
{
    private const long MaxLogSizeBytes = 64 * 1024;
    private readonly string _logDirectory;

    public UserActionLogger(string logDirectory)
    {
        _logDirectory = logDirectory;
        Directory.CreateDirectory(_logDirectory);
    }

    public void Log(string action)
    {
        var path = Path.Combine(_logDirectory, $"actions-{DateTime.Today:yyyy-MM-dd}.log");
        RotateIfNeeded(path);

        using var writer = new StreamWriter(path, append: true, Encoding.UTF8);
        writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {action}");
    }

    private static void RotateIfNeeded(string path)
    {
        if (!File.Exists(path))
        {
            return;
        }

        var info = new FileInfo(path);
        if (info.Length < MaxLogSizeBytes)
        {
            return;
        }

        var rotatedPath = Path.Combine(
            info.DirectoryName ?? string.Empty,
            $"{Path.GetFileNameWithoutExtension(info.Name)}-{DateTime.Now:HHmmss}{info.Extension}");
        File.Move(path, rotatedPath);
    }
}
