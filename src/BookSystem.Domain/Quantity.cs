using System.Globalization;

namespace BookSystem.Domain;

/// <summary>كمية أصناف: عدد صحيح غير سالب، وعملياتها checked.</summary>
public readonly record struct Quantity : IComparable<Quantity>
{
    public long Value { get; }

    private Quantity(long value) => Value = value;

    public static Quantity Zero => new(0);

    public static Quantity From(long value)
    {
        if (value < 0)
        {
            throw new DomainException("الكمية مينفعش تكون بالسالب.");
        }

        return new Quantity(value);
    }

    public static Quantity operator +(Quantity left, Quantity right) =>
        new(checked(left.Value + right.Value));

    public static Quantity operator -(Quantity left, Quantity right)
    {
        long result = checked(left.Value - right.Value);

        if (result < 0)
        {
            throw new DomainException("الكمية الناتجة بالسالب.");
        }

        return new Quantity(result);
    }

    public static bool operator <(Quantity left, Quantity right) => left.Value < right.Value;

    public static bool operator >(Quantity left, Quantity right) => left.Value > right.Value;

    public static bool operator <=(Quantity left, Quantity right) => left.Value <= right.Value;

    public static bool operator >=(Quantity left, Quantity right) => left.Value >= right.Value;

    public int CompareTo(Quantity other) => Value.CompareTo(other.Value);

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}
