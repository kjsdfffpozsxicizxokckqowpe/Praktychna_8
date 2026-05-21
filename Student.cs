sealed class Student
{
    public Student()
    {
    }

    public Student(string fullName, string recordBookNumber, double averageGrade)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        AverageGrade = Math.Clamp(Math.Round(averageGrade, 2), 0, 10);
    }

    public string FullName { get; set; } = string.Empty;
    public string RecordBookNumber { get; set; } = string.Empty;
    public double AverageGrade { get; set; }
    public List<GradeRecord> GradeHistory { get; set; } = [];

    public StudentRecord GetRecord()
    {
        return new StudentRecord(FullName, RecordBookNumber, AverageGrade);
    }
}
