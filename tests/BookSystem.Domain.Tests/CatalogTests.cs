using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class CatalogTests
{
    [Fact]
    public void Product_HasNoCodeAndNoStockByDesign()
    {
        Product product = Product.Create("كتاب الرياضيات");

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.True(product.IsActive);
        Assert.DoesNotContain(
            product.GetType().GetProperties(),
            property => property.Name.Contains("Code", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(
            product.GetType().GetProperties(),
            property => property.Name.Contains("Stock", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Product_RejectsEmptyName()
    {
        Assert.Throws<DomainException>(() => Product.Create(" "));
    }

    [Fact]
    public void Product_DeactivateAndActivate()
    {
        Product product = Product.Create("كتاب");

        product.Deactivate();
        Assert.False(product.IsActive);

        product.Activate();
        Assert.True(product.IsActive);
    }

    [Fact]
    public void ProductEdition_RequiresProduct()
    {
        Assert.Throws<DomainException>(() => ProductEdition.Create(Guid.Empty, "الطبعة الأولى"));
    }

    [Fact]
    public void ProductEdition_RejectsOutOfRangeYear()
    {
        Guid productId = Product.Create("كتاب").Id;

        Assert.Throws<DomainException>(() => ProductEdition.Create(productId, "الطبعة الأولى", 1800));
    }

    [Fact]
    public void ProductEdition_BelongsToItsProduct()
    {
        Product product = Product.Create("كتاب");
        ProductEdition edition = ProductEdition.Create(product.Id, "الطبعة الثانية", 2026);

        Assert.Equal(product.Id, edition.ProductId);
        Assert.Equal(2026, edition.Year);
    }

    [Fact]
    public void SellableItem_RequiresEdition()
    {
        Assert.Throws<DomainException>(() => SellableItem.Create(Guid.Empty, ProductCode.Create("BS-001")));
    }

    [Fact]
    public void SellableItem_CarriesTheProductCode()
    {
        ProductEdition edition = ProductEdition.Create(Product.Create("كتاب").Id, "الطبعة الأولى");
        SellableItem item = SellableItem.Create(edition.Id, ProductCode.Create("bs-001"));

        Assert.Equal(edition.Id, item.ProductEditionId);
        Assert.Equal("BS-001", item.Code.Value);
        Assert.True(item.IsActive);
    }
}
