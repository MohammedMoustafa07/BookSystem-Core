using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class QuantityTests
{
    [Fact]
    public void From_RejectsNegative()
    {
        Assert.Throws<DomainException>(() => Quantity.From(-1));
    }

    [Fact]
    public void From_AcceptsZero()
    {
        Assert.Equal(0, Quantity.From(0).Value);
    }

    [Fact]
    public void Addition_IsChecked()
    {
        Quantity max = Quantity.From(long.MaxValue);

        Assert.Throws<OverflowException>(() => _ = max + Quantity.From(1));
    }

    [Fact]
    public void Subtraction_RejectsNegativeResult()
    {
        Quantity five = Quantity.From(5);

        Assert.Throws<DomainException>(() => _ = five - Quantity.From(6));
    }

    [Fact]
    public void Subtraction_ReturnsZeroAtBoundary()
    {
        Assert.Equal(0, (Quantity.From(5) - Quantity.From(5)).Value);
    }
}
