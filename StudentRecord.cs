using System.Text.Json.Serialization;

readonly struct StudentRecord : IEquatable<StudentRecord>
{
    [JsonConstructor]
    public StudentRecord(string fullName, string recordBookNumber, double averageGrade)
    {
        FullName = fullName.Trim();
        RecordBookNumber = recordBookNumber.Trim();
        AverageGrade = Math.Clamp(Math.Round(averageGrade, 2), 0, 10);
    }

    public string FullName { get; }
    public string RecordBookNumber { get; }
    public double AverageGrade { get; }

    public void Deconstruct(out string fullName, out string recordBookNumber, out double averageGrade)
    {
        fullName = FullName;
        recordBookNumber = RecordBookNumber;
        averageGrade = AverageGrade;
    }

    public bool Equals(StudentRecord other)
    {
        return RecordBookNumber == other.RecordBookNumber;
    }

    public override bool Equals(object? obj)
    {
        return obj is StudentRecord other && Equals(other);
    }

    public override int GetHashCode()
    {
        return RecordBookNumber.GetHashCode();
    }

    public static bool operator ==(StudentRecord left, StudentRecord right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(StudentRecord left, StudentRecord right)
    {
        return !left.Equals(right);
    }

    public override string ToString()
    {
        return $"{RecordBookNumber} | {FullName} | {AverageGrade:F2}";
    }
}

