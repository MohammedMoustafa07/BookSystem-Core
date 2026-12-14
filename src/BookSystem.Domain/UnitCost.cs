using System.Globalization;

namespace BookSystem.Domain;

/// <summary>
/// تكلفة الوحدة بدقة 6 منازل. بتتحفظ كده عشان الحساب يفضل دقيق،
/// والتقريب لقرش واحد بيحصل في الآخر بس عند التحويل لمبلغ.
/// </summary>
public readonly record struct UnitCost : IComparable<UnitCost>
{
    public const int DecimalPlaces = 6;

    private const long ScaleFactor = 1_000_000;

    public long MicroUnits { get; }

    private UnitCost(long microUnits) => MicroUnits = microUnits;

    public static UnitCost Zero => new(0);

    public static UnitCost FromDecimal(decimal value)
    {
        if (value < 0)
        {
            throw new DomainException("تكلفة الوحدة مينفعش تكون بالسالب.");
        }

        decimal scaled = value * ScaleFactor;

        if (scaled != decimal.Truncate(scaled))
        {
            throw new DomainException("تكلفة الوحدة بتقبل 6 منازل على الأكثر.");
        }

        if (scaled > long.MaxValue)
        {
            throw new DomainException("تكلفة الوحدة أكبر من المدى المسموح.");
        }

        return new UnitCost((long)scaled);
    }

    public decimal ToDecimal() => MicroUnits / (decimal)ScaleFactor;

    /// <summary>تكلفة × كمية، والتقريب مرة واحدة عند الناتج النهائي.</summary>
    public Money MultiplyBy(Quantity quantity) =>
        Money.FromDecimal(
            decimal.Round(ToDecimal() * quantity.Value, Money.DecimalPlaces, MidpointRounding.AwayFromZero));

    public int CompareTo(UnitCost other) => MicroUnits.CompareTo(other.MicroUnits);

    public override string ToString() => ToDecimal().ToString("0.000000", CultureInfo.InvariantCulture);
}
