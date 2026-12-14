using System.Globalization;

namespace BookSystem.Domain;

/// <summary>نسبة مئوية بين 0 و 100 بدقة 4 منازل.</summary>
public readonly record struct Percentage : IComparable<Percentage>
{
    public const int DecimalPlaces = 4;

    private const long ScaleFactor = 10_000;

    public long ScaledValue { get; }

    private Percentage(long scaledValue) => ScaledValue = scaledValue;

    public static Percentage Zero => new(0);

    public static Percentage FromDecimal(decimal value)
    {
        if (value < 0m || value > 100m)
        {
            throw new DomainException("النسبة لازم تكون بين 0 و 100.");
        }

        decimal scaled = value * ScaleFactor;

        if (scaled != decimal.Truncate(scaled))
        {
            throw new DomainException("النسبة بتقبل 4 منازل على الأكثر.");
        }

        return new Percentage((long)scaled);
    }

    public decimal ToDecimal() => ScaledValue / (decimal)ScaleFactor;

    /// <summary>بيحسب قيمة النسبة من مبلغ، بالتقريب AwayFromZero لقرش واحد.</summary>
    public Money ApplyTo(Money amount) =>
        Money.FromDecimal(
            decimal.Round(amount.ToDecimal() * ToDecimal() / 100m, Money.DecimalPlaces, MidpointRounding.AwayFromZero));

    public int CompareTo(Percentage other) => ScaledValue.CompareTo(other.ScaledValue);

    public override string ToString() => ToDecimal().ToString("0.0000", CultureInfo.InvariantCulture);
}
