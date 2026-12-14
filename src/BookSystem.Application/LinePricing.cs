using BookSystem.Domain;

namespace BookSystem.Application;

/// <summary>سطر مسعّر جاهز للعرض أو للترحيل.</summary>
public sealed record PricedLine(
    ProductCode Code,
    Quantity Quantity,
    UnitCost UnitCost,
    Percentage Discount,
    Money Gross,
    Money DiscountAmount,
    Money Total);

/// <summary>
/// تسعير سطر واحد: التكلفة × الكمية بدقة 6 منازل، وبعدها الخصم،
/// والتقريب لقرش واحد بيحصل مرة واحدة في آخر كل خطوة.
/// </summary>
public static class LinePricing
{
    public static PricedLine Price(
        ProductCode code,
        Quantity quantity,
        UnitCost unitCost,
        Percentage discount)
    {
        Money gross = unitCost.MultiplyBy(quantity);
        Money discountAmount = discount.ApplyTo(gross);
        Money total = gross - discountAmount;

        return new PricedLine(code, quantity, unitCost, discount, gross, discountAmount, total);
    }
}
