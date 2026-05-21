using System.Diagnostics;
using System.Text;

static class PerformanceTest
{
    public static string Compare(int count)
    {
        var builder = new StringBuilder();
        var stopwatch = Stopwatch.StartNew();
        var structArray = new StudentRecord[count];
        for (var i = 0; i < count; i++)
        {
            structArray[i] = new StudentRecord($"Student {i}", i.ToString("D8"), i % 11);
        }

        stopwatch.Stop();
        var structFill = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        Array.Sort(structArray, (left, right) => left.AverageGrade.CompareTo(right.AverageGrade));
        stopwatch.Stop();
        var structSort = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        var structFound = structArray.FirstOrDefault(item => item.RecordBookNumber == "00010000");
        stopwatch.Stop();
        var structSearch = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        var classArray = new Student[count];
        for (var i = 0; i < count; i++)
        {
            classArray[i] = new Student($"Student {i}", i.ToString("D8"), i % 11);
        }

        stopwatch.Stop();
        var classFill = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        Array.Sort(classArray, (left, right) => left.AverageGrade.CompareTo(right.AverageGrade));
        stopwatch.Stop();
        var classSort = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        var classFound = classArray.FirstOrDefault(item => item.RecordBookNumber == "00010000");
        stopwatch.Stop();
        var classSearch = stopwatch.ElapsedMilliseconds;

        var memory = GC.GetTotalMemory(true);

        builder.AppendLine("Операція | struct | class");
        builder.AppendLine($"Заповнення | {structFill} ms | {classFill} ms");
        builder.AppendLine($"Сортування | {structSort} ms | {classSort} ms");
        builder.AppendLine($"Пошук | {structSearch} ms | {classSearch} ms");
        builder.AppendLine($"Знайдено struct: {structFound}");
        builder.AppendLine($"Знайдено class: {classFound?.GetRecord()}");
        builder.AppendLine($"Пам'ять після тесту: {memory / 1024.0 / 1024.0:F2} MB");
        return builder.ToString();
    }
}
