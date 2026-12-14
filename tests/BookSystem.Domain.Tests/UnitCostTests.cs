using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class UnitCostTests
{
    [Fact]
    public void FromDecimal_KeepsSixDecimals()
    {
        UnitCost cost = UnitCost.FromDecimal(1.234567m);

        Assert.Equal(1234567L, cost.MicroUnits);
        Assert.Equal(1.234567m, cost.ToDecimal());
    }

    [Fact]
    public void FromDecimal_RejectsSevenDecimals()
    {
        Assert.Throws<DomainException>(() => UnitCost.FromDecimal(0.0000001m));
    }

    [Fact]
    public void FromDecimal_RejectsNegative()
    {
        Assert.Throws<DomainException>(() => UnitCost.FromDecimal(-0.01m));
    }

    [Fact]
    public void MultiplyBy_DoesNotRoundEarly()
    {
        // 0.000001 × 1 = 0.000001 جنيه، وده بيتقرب لصفر قرش في الآخر بس.
        UnitCost cost = UnitCost.FromDecimal(0.000001m);

        Assert.Equal(0.00m, cost.MultiplyBy(Quantity.From(1)).ToDecimal());
    }

    [Fact]
    public void MultiplyBy_KeepsPrecisionAcrossLargeQuantities()
    {
        // 0.333333 × 3 = 0.999999 جنيه، ولازم يطلع 1.00 جنيه بعد التقريب مرة واحدة.
        UnitCost cost = UnitCost.FromDecimal(0.333333m);

        Assert.Equal(1.00m, cost.MultiplyBy(Quantity.From(3)).ToDecimal());
    }

    [Fact]
    public void MultiplyBy_RoundsHalfAwayFromZero()
    {
        // 0.005 × 1 = 0.005 جنيه، ونص القرش بيتقرب لفوق.
        Assert.Equal(0.01m, UnitCost.FromDecimal(0.005m).MultiplyBy(Quantity.From(1)).ToDecimal());
    }
}
