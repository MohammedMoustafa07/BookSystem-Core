using System.Globalization;

namespace BookSystem.Domain;

/// <summary>
/// مبلغ بالجنيه المصري. بيتخزن بوحدات صغرى (قروش) عشان مفيش أخطاء فاصلة عائمة،
/// والعمليات الحسابية كلها checked عشان أي تجاوز يوقف فورًا بدل ما يلف بصمت.
/// </summary>
public readonly record struct Money : IComparable<Money>
{
    public const string CurrencyCode = "EGP";
    public const int DecimalPlaces = 2;

    private const long ScaleFactor = 100;

    public long MinorUnits { get; }

    private Money(long minorUnits) => MinorUnits = minorUnits;

    public static Money Zero => new(0);

    public static Money FromMinorUnits(long minorUnits) => new(minorUnits);

    /// <summary>يبني مبلغ من رقم عشري، ويرفض أي رقم فيه أكتر من منزلتين.</summary>
    public static Money FromDecimal(decimal amount)
    {
        decimal scaled = amount * ScaleFactor;

        if (scaled != decimal.Truncate(scaled))
        {
            throw new DomainException("المبلغ بيقبل منزلتين عشريتين على الأكثر.");
        }

        if (scaled > long.MaxValue || scaled < long.MinValue)
        {
            throw new DomainException("المبلغ أكبر من المدى المسموح.");
        }

        return new Money((long)scaled);
    }

    public decimal ToDecimal() => MinorUnits / (decimal)ScaleFactor;

    public static Money operator +(Money left, Money right) =>
        new(checked(left.MinorUnits + right.MinorUnits));

    public static Money operator -(Money left, Money right) =>
        new(checked(left.MinorUnits - right.MinorUnits));

    public static Money operator -(Money value) => new(checked(-value.MinorUnits));

    /// <summary>ضرب مبلغ في معامل، بالتقريب AwayFromZero مرة واحدة في الآخر.</summary>
    public static Money Multiply(Money money, decimal factor) =>
        FromDecimal(decimal.Round(money.ToDecimal() * factor, DecimalPlaces, MidpointRounding.AwayFromZero));

    public static bool operator <(Money left, Money right) => left.MinorUnits < right.MinorUnits;

    public static bool operator >(Money left, Money right) => left.MinorUnits > right.MinorUnits;

    public static bool operator <=(Money left, Money right) => left.MinorUnits <= right.MinorUnits;

    public static bool operator >=(Money left, Money right) => left.MinorUnits >= right.MinorUnits;

    public int CompareTo(Money other) => MinorUnits.CompareTo(other.MinorUnits);

    public override string ToString() =>
        string.Concat(ToDecimal().ToString("0.00", CultureInfo.InvariantCulture), " ", CurrencyCode);
}
