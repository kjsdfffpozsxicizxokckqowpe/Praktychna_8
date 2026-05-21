using System.Globalization;
using System.Text;

sealed class StudentGroup
{
    private StudentRecord[] _records = [];

    public StudentGroup()
    {
    }

    public StudentGroup(string name)
    {
        Name = name;
    }

    public string Name { get; set; } = "Без назви";
    public List<Student> Students { get; set; } = [];
    public Point[] LabPlaces { get; set; } = [];

    public void AddStudent(Student student)
    {
        Students.Add(student);
    }

    public void OptimizeStorage()
    {
        _records = GetAllRecords();
    }

    public StudentRecord[] GetAllRecords()
    {
        return _records.Length > 0 ? _records : Students.Select(student => student.GetRecord()).ToArray();
    }

    public GradeRecord[] GetGradeHistory()
    {
        return Students.SelectMany(student => student.GradeHistory).ToArray();
    }

    public string GetGradeHistoryReport()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Група: {Name}");
        builder.AppendLine($"Кількість студентів: {Students.Count}");
        builder.AppendLine();
        builder.AppendLine("Студенти:");
        foreach (var student in Students)
        {
            builder.AppendLine($"{student.RecordBookNumber} | {student.FullName} | середній бал: {student.AverageGrade:F2}");
        }

        builder.AppendLine();
        builder.AppendLine("Історія оцінок:");
        foreach (var record in GetGradeHistory())
        {
            builder.AppendLine(record.ToString());
        }

        builder.AppendLine();
        builder.AppendLine("Лабораторні місця:");
        foreach (var point in LabPlaces)
        {
            builder.AppendLine(point.ToString());
        }

        return builder.ToString();
    }

    public void Save(string filePath, StorageFormat format)
    {
        var manager = new FileManager(Directory.GetCurrentDirectory());
        switch (format)
        {
            case StorageFormat.Json:
                manager.SaveToJson(this, filePath);
                break;
            case StorageFormat.Text:
                manager.SaveToText(ToTextFormat(), filePath);
                break;
            default:
                throw new InvalidFileFormatException("Непідтримуваний формат збереження.");
        }
    }

    public static StudentGroup Load(string filePath, StorageFormat format)
    {
        var manager = new FileManager(Directory.GetCurrentDirectory());
        return format switch
        {
            StorageFormat.Json => manager.LoadFromJson<StudentGroup>(filePath),
            StorageFormat.Text => FromTextFormat(manager.ReadFromText(filePath)),
            _ => throw new InvalidFileFormatException("Непідтримуваний формат завантаження.")
        };
    }

    public void ExportGradesToCsv(string filePath)
    {
        var manager = new FileManager(Directory.GetCurrentDirectory());
        manager.ExportToCsv(this, filePath);
    }

    public void ImportStudentsFromText(string content)
    {
        using var reader = new StringReader(content);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            var parts = line.Split(';', StringSplitOptions.TrimEntries);
            if (parts.Length < 3 || !TryParseDouble(parts[2], out var average))
            {
                continue;
            }

            Students.Add(new Student(parts[0], parts[1], average));
        }
    }

    private string ToTextFormat()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Group;{Name}");

        foreach (var student in Students)
        {
            builder.AppendLine($"Student;{student.FullName};{student.RecordBookNumber};{student.AverageGrade.ToString("F2", CultureInfo.InvariantCulture)}");
            foreach (var grade in student.GradeHistory)
            {
                builder.AppendLine($"Grade;{student.RecordBookNumber};{grade.Subject};{grade.Grade.ToString("F2", CultureInfo.InvariantCulture)};{grade.Date:yyyy-MM-dd}");
            }
        }

        return builder.ToString();
    }

    private static StudentGroup FromTextFormat(string content)
    {
        var group = new StudentGroup();
        var studentsByBook = new Dictionary<string, Student>();

        using var reader = new StringReader(content);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';', StringSplitOptions.TrimEntries);
            if (parts[0] == "Group" && parts.Length >= 2)
            {
                group.Name = parts[1];
            }
            else if (parts[0] == "Student" && parts.Length >= 4 && TryParseDouble(parts[3], out var average))
            {
                var student = new Student(parts[1], parts[2], average);
                group.Students.Add(student);
                studentsByBook[student.RecordBookNumber] = student;
            }
            else if (parts[0] == "Grade" && parts.Length >= 5 && studentsByBook.TryGetValue(parts[1], out var student)
                && TryParseDouble(parts[3], out var grade) && DateTime.TryParse(parts[4], out var date))
            {
                student.GradeHistory.Add(new GradeRecord(parts[2], grade, date));
            }
        }

        return group;
    }

    private static bool TryParseDouble(string value, out double result)
    {
        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result)
            || double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out result);
    }
}
