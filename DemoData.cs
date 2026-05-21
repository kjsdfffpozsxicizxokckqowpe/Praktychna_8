static class DemoData
{
    public static StudentGroup CreateGroup()
    {
        var group = new StudentGroup("КН-51");
        var first = new Student("Куцевич Андрій Сергійович", "12345678", 9.4);
        first.GradeHistory.Add(new GradeRecord("ООП", 9.5, DateTime.Today.AddDays(-10)));
        first.GradeHistory.Add(new GradeRecord("Структури даних", 10, DateTime.Today.AddDays(-3)));

        var second = new Student("Петренко Іван Олегович", "87654321", 7.2);
        second.GradeHistory.Add(new GradeRecord("ООП", 7, DateTime.Today.AddDays(-8)));
        second.GradeHistory.Add(new GradeRecord("Структури даних", 8, DateTime.Today.AddDays(-2)));

        group.AddStudent(first);
        group.AddStudent(second);
        group.LabPlaces = [new Point(1, 1), new Point(1, 2), new Point(2, 1)];
        return group;
    }
}
