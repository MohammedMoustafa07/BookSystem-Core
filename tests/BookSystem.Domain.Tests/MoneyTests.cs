using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void FromDecimal_KeepsTwoDecimalsInMinorUnits()
    {
        Money money = Money.FromDecimal(12.34m);

        Assert.Equal(1234L, money.MinorUnits);
        Assert.Equal(12.34m, money.ToDecimal());
    }

    [Fact]
    public void FromDecimal_RejectsMoreThanTwoDecimals()
    {
        Assert.Throws<DomainException>(() => Money.FromDecimal(12.345m));
    }

    [Fact]
    public void FromDecimal_AcceptsTrailingZerosBeyondTwoDecimals()
    {
        Money money = Money.FromDecimal(12.3400m);

        Assert.Equal(1234L, money.MinorUnits);
    }

    [Fact]
    public void Multiply_RoundsHalfAwayFromZero()
    {
        Assert.Equal(1.01m, Money.Multiply(Money.FromDecimal(1.00m), 1.005m).ToDecimal());
        Assert.Equal(2.02m, Money.Multiply(Money.FromDecimal(2.00m), 1.0075m).ToDecimal());
    }

    [Fact]
    public void Multiply_RoundsNegativeHalfAwayFromZero()
    {
        Money result = Money.Multiply(Money.FromDecimal(-1.00m), 1.005m);

        Assert.Equal(-1.01m, result.ToDecimal());
    }

    [Fact]
    public void Addition_IsCheckedOnOverflow()
    {
        Money max = Money.FromMinorUnits(long.MaxValue);

        Assert.Throws<OverflowException>(() => _ = max + Money.FromMinorUnits(1));
    }

    [Fact]
    public void Subtraction_IsCheckedOnOverflow()
    {
        Money min = Money.FromMinorUnits(long.MinValue);

        Assert.Throws<OverflowException>(() => _ = min - Money.FromMinorUnits(1));
    }

    [Fact]
    public void Comparison_UsesMinorUnits()
    {
        Assert.True(Money.FromDecimal(10.00m) > Money.FromDecimal(9.99m));
        Assert.True(Money.FromDecimal(9.99m) < Money.FromDecimal(10.00m));
        Assert.Equal(Money.FromDecimal(5.00m), Money.FromMinorUnits(500));
    }

    [Fact]
    public void ToString_UsesEgyptianPound()
    {
        Assert.Equal("12.34 EGP", Money.FromDecimal(12.34m).ToString());
    }
}
