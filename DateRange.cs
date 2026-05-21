using System.Text.Json.Serialization;

readonly struct DateRange : IEquatable<DateRange>
{
    [JsonConstructor]
    public DateRange(DateTime start, DateTime end)
    {
        Start = start <= end ? start.Date : end.Date;
        End = start <= end ? end.Date : start.Date;
    }

    public DateTime Start { get; }
    public DateTime End { get; }
    public int Days => (End - Start).Days + 1;

    public bool Overlaps(DateRange other)
    {
        return Start <= other.End && other.Start <= End;
    }

    public void Deconstruct(out DateTime start, out DateTime end)
    {
        start = Start;
        end = End;
    }

    public bool Equals(DateRange other)
    {
        return Start.Equals(other.Start) && End.Equals(other.End);
    }

    public override bool Equals(object? obj)
    {
        return obj is DateRange other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Start, End);
    }

    public static bool operator ==(DateRange left, DateRange right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(DateRange left, DateRange right)
    {
        return !left.Equals(right);
    }

    public static bool operator >(DateRange left, DateRange right)
    {
        return left.Days > right.Days;
    }

    public static bool operator <(DateRange left, DateRange right)
    {
        return left.Days < right.Days;
    }

    public override string ToString()
    {
        return $"{Start:dd.MM.yyyy} - {End:dd.MM.yyyy}, днів: {Days}";
    }
}
