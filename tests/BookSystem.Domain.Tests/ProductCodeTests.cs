using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class ProductCodeTests
{
    [Fact]
    public void Create_TrimsAndUppercases()
    {
        ProductCode code = ProductCode.Create("  bs-001  ");

        Assert.Equal("BS-001", code.Value);
    }

    [Fact]
    public void Create_NormalizesSoComparisonIgnoresCase()
    {
        ProductCode lower = ProductCode.Create("bs-001");
        ProductCode upper = ProductCode.Create("BS-001");

        Assert.Equal(lower, upper);
        Assert.True(lower == upper);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_RejectsEmpty(string? raw)
    {
        Assert.Throws<DomainException>(() => ProductCode.Create(raw));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("A1234567890123456789012345678901234567890123456789X")]
    public void Create_RejectsOutOfRangeLength(string raw)
    {
        Assert.Throws<DomainException>(() => ProductCode.Create(raw));
    }

    [Fact]
    public void Create_AcceptsMinimumAndMaximumLength()
    {
        Assert.Equal("AB", ProductCode.Create("ab").Value);
        Assert.Equal(50, ProductCode.Create(new string('X', 50)).Value.Length);
    }

    [Theory]
    [InlineData("BS 001")]
    [InlineData("BS/001")]
    [InlineData("BS#001")]
    public void Create_RejectsUnsupportedCharacters(string raw)
    {
        Assert.Throws<DomainException>(() => ProductCode.Create(raw));
    }

    [Fact]
    public void Create_AcceptsArabicLetters()
    {
        Assert.Equal("كتاب-01", ProductCode.Create("كتاب-01").Value);
    }

    [Fact]
    public void Create_DoesNotTreatTwoDifferentCodesAsEqual()
    {
        Assert.NotEqual(ProductCode.Create("BS-001"), ProductCode.Create("BS-002"));
    }
}
