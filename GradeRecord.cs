using System.Text.Json.Serialization;

readonly struct GradeRecord : IEquatable<GradeRecord>
{
    [JsonConstructor]
    public GradeRecord(string subject, double grade, DateTime date)
    {
        Subject = subject.Trim();
        Grade = Math.Clamp(Math.Round(grade, 2), 0, 10);
        Date = date.Date;
    }

    public string Subject { get; }
    public double Grade { get; }
    public DateTime Date { get; }

    public void Deconstruct(out string subject, out double grade, out DateTime date)
    {
        subject = Subject;
        grade = Grade;
        date = Date;
    }

    public bool Equals(GradeRecord other)
    {
        return Subject == other.Subject && Grade.Equals(other.Grade) && Date.Equals(other.Date);
    }

    public override bool Equals(object? obj)
    {
        return obj is GradeRecord other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Subject, Grade, Date);
    }

    public static bool operator ==(GradeRecord left, GradeRecord right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(GradeRecord left, GradeRecord right)
    {
        return !left.Equals(right);
    }

    public override string ToString()
    {
        return $"{Subject}: {Grade:F2} від {Date:dd.MM.yyyy}";
    }
}
