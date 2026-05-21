using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

var root = Directory.GetCurrentDirectory();
var fileManager = new FileManager(root);
var logger = new UserActionLogger(fileManager.LogDirectory);
var dataFile = Path.Combine(root, "Data", "group.json");
var textFile = Path.Combine(root, "Data", "group.txt");
var csvFile = Path.Combine(fileManager.ReportDirectory, "grades.csv");
var reportFile = Path.Combine(fileManager.ReportDirectory, "group-report.txt");
var importFile = Path.Combine(fileManager.ReportDirectory, "import-students.txt");
var group = DemoData.CreateGroup();

logger.Log("Програму запущено");

while (true)
{
    PrintMenu(group);
    var choice = Read("Ваш вибір: ");
    logger.Log($"Обрано пункт меню: {choice}");

    try
    {
        switch (choice)
        {
            case "38":
                DemoStructures(group);
                break;
            case "39":
                Console.WriteLine(PerformanceTest.Compare(50000));
                break;
            case "40":
                Console.WriteLine(group.Students[0].GetRecord());
                break;
            case "41":
                Console.WriteLine(group.GetGradeHistoryReport());
                break;
            case "42":
                TestEquality();
                break;
            case "43":
                group.OptimizeStorage();
                Console.WriteLine("Оптимізацію виконано.");
                Console.WriteLine(string.Join(Environment.NewLine, group.GetAllRecords().Select(item => item.ToString())));
                break;
            case "44":
                group.Save(dataFile, StorageFormat.Json);
                Console.WriteLine($"Групу збережено у JSON: {dataFile}");
                break;
            case "45":
                group = StudentGroup.Load(dataFile, StorageFormat.Json);
                Console.WriteLine($"Групу завантажено з JSON: {dataFile}");
                break;
            case "46":
                group.ExportGradesToCsv(csvFile);
                Console.WriteLine($"Оцінки експортовано у CSV: {csvFile}");
                break;
            case "47":
                fileManager.SaveToText(group.GetGradeHistoryReport(), reportFile);
                group.Save(textFile, StorageFormat.Text);
                Console.WriteLine($"Звіт збережено: {reportFile}");
                Console.WriteLine($"Текстову копію групи збережено: {textFile}");
                break;
            case "48":
                if (!File.Exists(dataFile))
                {
                    group.Save(dataFile, StorageFormat.Json);
                }

                var backupPath = fileManager.CreateBackup(dataFile);
                Console.WriteLine($"Резервну копію створено: {backupPath}");
                break;
            case "49":
                PrintFiles(fileManager.GetDirectoryFiles(fileManager.BackupDirectory));
                break;
            case "50":
                EnsureImportSample(importFile);
                var beforeCount = group.Students.Count;
                group.ImportStudentsFromText(fileManager.ReadFromText(importFile));
                Console.WriteLine($"Імпортовано студентів: {group.Students.Count - beforeCount}");
                Console.WriteLine($"Файл імпорту: {importFile}");
                break;
            case "51":
                var removed = fileManager.CleanOldBackups(30);
                Console.WriteLine($"Видалено старих бекапів: {removed}");
                break;
            case "52":
                TestFileExceptions(fileManager);
                break;
            case "53":
                DemoDateRange();
                break;
            case "0":
                logger.Log("Програму завершено");
                return;
            default:
                Console.WriteLine("Пункти 1-37 належать попереднім практичним. У цій роботі активні пункти 38-53.");
                break;
        }
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine($"Файл не знайдено: {ex.FileName}");
        logger.Log($"FileNotFoundException: {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"Немає доступу до файлу або папки: {ex.Message}");
        logger.Log($"UnauthorizedAccessException: {ex.Message}");
    }
    catch (IOException ex)
    {
        Console.WriteLine($"Помилка введення/виведення: {ex.Message}");
        logger.Log($"IOException: {ex.Message}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"Помилка JSON: {ex.Message}");
        logger.Log($"JsonException: {ex.Message}");
    }
    catch (InvalidFileFormatException ex)
    {
        Console.WriteLine($"Неправильний формат файлу: {ex.Message}");
        logger.Log($"InvalidFileFormatException: {ex.Message}");
    }

    Pause();
}

static void PrintMenu(StudentGroup group)
{
    if (!Console.IsOutputRedirected)
    {
        Console.Clear();
    }

    Console.WriteLine("Student Group Management System: робота з файлами");
    Console.WriteLine($"Група: {group.Name}, студентів: {group.Students.Count}");
    Console.WriteLine("1-37. Пункти попередніх практичних");
    Console.WriteLine("38. Продемонструвати роботу зі структурами");
    Console.WriteLine("39. Порівняти продуктивність struct vs class");
    Console.WriteLine("40. Перетворити студента у StudentRecord");
    Console.WriteLine("41. Показати звіт групи");
    Console.WriteLine("42. Тестування Equals та IEquatable<T>");
    Console.WriteLine("43. Оптимізація зберігання даних групи");
    Console.WriteLine("44. Зберегти групу у JSON");
    Console.WriteLine("45. Завантажити групу з JSON");
    Console.WriteLine("46. Експорт оцінок у CSV");
    Console.WriteLine("47. Зберегти звіт у текстовий файл");
    Console.WriteLine("48. Створити резервну копію");
    Console.WriteLine("49. Переглянути файли в папці Backups");
    Console.WriteLine("50. Імпорт студентів з текстового файлу");
    Console.WriteLine("51. Очистити старі бекапи");
    Console.WriteLine("52. Тестування обробки винятків");
    Console.WriteLine("53. Варіант з ПР7: DateRange");
    Console.WriteLine("0. Вийти");
}

static void DemoStructures(StudentGroup group)
{
    var point = new Point(2, 4);
    var grade = new GradeRecord("ООП", 9.5, DateTime.Today);
    var complex = new ComplexNumber(3, 4);
    Console.WriteLine(point);
    Console.WriteLine(grade);
    Console.WriteLine(group.Students[0].GetRecord());
    Console.WriteLine(complex);
    var (x, y) = point;
    Console.WriteLine($"Deconstruct Point: {x}, {y}");
}

static void TestEquality()
{
    var first = new Point(1, 2);
    var second = new Point(1, 2);
    var gradeA = new GradeRecord("ООП", 10, DateTime.Today);
    var gradeB = new GradeRecord("ООП", 10, DateTime.Today);
    Console.WriteLine($"Point Equals: {first.Equals(second)}");
    Console.WriteLine($"Point ==: {first == second}");
    Console.WriteLine($"GradeRecord Equals: {gradeA.Equals(gradeB)}");
    Console.WriteLine($"GradeRecord !=: {gradeA != gradeB}");
}

static void DemoDateRange()
{
    var first = new DateRange(new DateTime(2026, 5, 1), new DateTime(2026, 5, 10));
    var second = new DateRange(new DateTime(2026, 5, 5), new DateTime(2026, 5, 20));
    Console.WriteLine(first);
    Console.WriteLine(second);
    Console.WriteLine($"first < second: {first < second}");
    Console.WriteLine($"Перетин: {first.Overlaps(second)}");
}

static void PrintFiles(IReadOnlyList<FileInfo> files)
{
    if (files.Count == 0)
    {
        Console.WriteLine("Папка порожня.");
        return;
    }

    foreach (var file in files)
    {
        Console.WriteLine($"{file.Name} | {file.Length} байт | {file.LastWriteTime:dd.MM.yyyy HH:mm}");
    }
}

static void EnsureImportSample(string importFile)
{
    if (File.Exists(importFile))
    {
        return;
    }

    File.WriteAllLines(importFile,
    [
        "# Формат: ПІБ;Номер залікової;Середній бал",
        "Мельник Олена Ігорівна;11223344;8.6",
        "Шевченко Максим Петрович;44332211;9.1"
    ], Encoding.UTF8);
}

static void TestFileExceptions(FileManager fileManager)
{
    Console.WriteLine("Перевірка FileNotFoundException:");
    TryShow(() => fileManager.ReadFromText(Path.Combine(fileManager.ReportDirectory, "missing.txt")));

    Console.WriteLine("Перевірка InvalidFileFormatException:");
    TryShow(() => fileManager.SaveToText("test", Path.Combine(fileManager.ReportDirectory, "wrong.csv")));

    Console.WriteLine("Перевірка JsonException:");
    var brokenJson = Path.Combine(fileManager.ReportDirectory, "broken.json");
    File.WriteAllText(brokenJson, "{ broken json", Encoding.UTF8);
    TryShow(() => fileManager.LoadFromJson<StudentGroup>(brokenJson));
}

static void TryShow(Action action)
{
    try
    {
        action();
    }
    catch (Exception ex) when (ex is FileNotFoundException or InvalidFileFormatException or JsonException)
    {
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
    }
}

static string Read(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim().Trim('\ufeff') ?? string.Empty;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Enter...");
    Console.ReadLine();
}
