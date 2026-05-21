using System.Text.Json.Serialization;

readonly struct ComplexNumber : IEquatable<ComplexNumber>
{
    [JsonConstructor]
    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public double Real { get; }
    public double Imaginary { get; }

    public double Magnitude => Math.Sqrt(Real * Real + Imaginary * Imaginary);

    public void Deconstruct(out double real, out double imaginary)
    {
        real = Real;
        imaginary = Imaginary;
    }

    public bool Equals(ComplexNumber other)
    {
        return Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);
    }

    public override bool Equals(object? obj)
    {
        return obj is ComplexNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    public static bool operator ==(ComplexNumber left, ComplexNumber right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(ComplexNumber left, ComplexNumber right)
    {
        return !left.Equals(right);
    }

    public override string ToString()
    {
        var sign = Imaginary >= 0 ? "+" : "-";
        return $"{Real:F2} {sign} {Math.Abs(Imaginary):F2}i, |z|={Magnitude:F2}";
    }
}

