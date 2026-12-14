using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class PercentageTests
{
    [Fact]
    public void FromDecimal_KeepsFourDecimals()
    {
        Assert.Equal(12.3456m, Percentage.FromDecimal(12.3456m).ToDecimal());
    }

    [Fact]
    public void FromDecimal_RejectsMoreThanFourDecimals()
    {
        Assert.Throws<DomainException>(() => Percentage.FromDecimal(12.34567m));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void FromDecimal_RejectsOutOfRange(decimal value)
    {
        Assert.Throws<DomainException>(() => Percentage.FromDecimal(value));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void FromDecimal_AcceptsBoundaries(decimal value)
    {
        Assert.Equal(value, Percentage.FromDecimal(value).ToDecimal());
    }

    [Fact]
    public void ApplyTo_RoundsHalfAwayFromZero()
    {
        // 10% من 100.05 = 10.005، وبيتقرب لـ10.01.
        Assert.Equal(10.01m, Percentage.FromDecimal(10m).ApplyTo(Money.FromDecimal(100.05m)).ToDecimal());
    }

    [Fact]
    public void ApplyTo_ZeroPercentReturnsZero()
    {
        Assert.Equal(0.00m, Percentage.Zero.ApplyTo(Money.FromDecimal(250m)).ToDecimal());
    }
}
