using System.Globalization;
using System.Text;
using System.Text.Json;

sealed class FileManager
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string RootDirectory { get; }
    public string BackupDirectory => Path.Combine(RootDirectory, "Backups");
    public string ReportDirectory => Path.Combine(RootDirectory, "Reports");
    public string LogDirectory => Path.Combine(RootDirectory, "Logs");

    public FileManager(string rootDirectory)
    {
        RootDirectory = rootDirectory;
        EnsureWorkingDirectories();
    }

    public void EnsureWorkingDirectories()
    {
        Directory.CreateDirectory(BackupDirectory);
        Directory.CreateDirectory(ReportDirectory);
        Directory.CreateDirectory(LogDirectory);
        Directory.CreateDirectory(Path.Combine(RootDirectory, "Data"));
    }

    public void SaveToJson<T>(T data, string filePath)
    {
        ValidateExtension(filePath, ".json");
        EnsureParentDirectory(filePath);
        var json = JsonSerializer.Serialize(data, JsonOptions);
        File.WriteAllText(filePath, json, Encoding.UTF8);
    }

    public T LoadFromJson<T>(string filePath)
    {
        ValidateExtension(filePath, ".json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл не знайдено.", filePath);
        }

        var json = File.ReadAllText(filePath, Encoding.UTF8);
        return JsonSerializer.Deserialize<T>(json, JsonOptions)
            ?? throw new JsonException("JSON не містить даних потрібного типу.");
    }

    public void SaveToText(string content, string filePath)
    {
        ValidateExtension(filePath, ".txt");
        EnsureParentDirectory(filePath);
        using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
        writer.Write(content);
    }

    public string ReadFromText(string filePath)
    {
        ValidateExtension(filePath, ".txt");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Текстовий файл не знайдено.", filePath);
        }

        using var reader = new StreamReader(filePath, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    public void ExportToCsv(StudentGroup group, string filePath)
    {
        ValidateExtension(filePath, ".csv");
        EnsureParentDirectory(filePath);

        using var writer = new StreamWriter(filePath, false, new UTF8Encoding(true));
        writer.WriteLine("Student;RecordBookNumber;Subject;Grade;Date");

        foreach (var student in group.Students)
        {
            foreach (var grade in student.GradeHistory)
            {
                writer.WriteLine(string.Join(';',
                    Escape(student.FullName),
                    Escape(student.RecordBookNumber),
                    Escape(grade.Subject),
                    grade.Grade.ToString("F2", CultureInfo.InvariantCulture),
                    grade.Date.ToString("yyyy-MM-dd")));
            }
        }
    }

    public string CreateBackup(string sourcePath)
    {
        if (!File.Exists(sourcePath))
        {
            throw new FileNotFoundException("Неможливо створити резервну копію: файл-джерело не знайдено.", sourcePath);
        }

        Directory.CreateDirectory(BackupDirectory);
        var sourceName = Path.GetFileNameWithoutExtension(sourcePath);
        var extension = Path.GetExtension(sourcePath);
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupPath = Path.Combine(BackupDirectory, $"{sourceName}_{stamp}{extension}");
        File.Copy(sourcePath, backupPath, overwrite: false);
        return backupPath;
    }

    public int CleanOldBackups(int daysOld)
    {
        Directory.CreateDirectory(BackupDirectory);
        var border = DateTime.Now.AddDays(-daysOld);
        var removed = 0;

        foreach (var file in new DirectoryInfo(BackupDirectory).EnumerateFiles())
        {
            if (file.LastWriteTime < border)
            {
                file.Delete();
                removed++;
            }
        }

        return removed;
    }

    public void CopyFile(string sourcePath, string destinationPath)
    {
        EnsureParentDirectory(destinationPath);
        File.Copy(sourcePath, destinationPath, overwrite: true);
    }

    public void MoveFile(string sourcePath, string destinationPath)
    {
        EnsureParentDirectory(destinationPath);
        File.Move(sourcePath, destinationPath, overwrite: true);
    }

    public void DeleteFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public IReadOnlyList<FileInfo> GetDirectoryFiles(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            return [];
        }

        return new DirectoryInfo(directoryPath)
            .EnumerateFiles()
            .OrderByDescending(file => file.LastWriteTime)
            .ToList();
    }

    private static void ValidateExtension(string filePath, string expectedExtension)
    {
        var actual = Path.GetExtension(filePath);
        if (!string.Equals(actual, expectedExtension, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidFileFormatException($"Очікувався файл формату {expectedExtension}, отримано: {actual}.");
        }
    }

    private static void EnsureParentDirectory(string filePath)
    {
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static string Escape(string? value)
    {
        value ??= string.Empty;
        return value.Contains(';') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}
