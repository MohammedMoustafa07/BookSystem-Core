namespace BookSystem.Domain;

/// <summary>طبعة من المادة (مثل: الطبعة الثانية 2026). بتنتمي لمادة، وملهاش كود ولا مخزون.</summary>
public sealed class ProductEdition
{
    public const int MaxNameLength = 100;
    public const int MinYear = 1900;
    public const int MaxYear = 2100;

    public Guid Id { get; }

    public Guid ProductId { get; }

    public string Name { get; private set; }

    public int? Year { get; private set; }

    private ProductEdition(Guid id, Guid productId, string name, int? year)
    {
        Id = id;
        ProductId = productId;
        Name = name;
        Year = year;
    }

    public static ProductEdition Create(Guid productId, string name, int? year = null)
    {
        if (productId == Guid.Empty)
        {
            throw new DomainException("المادة مطلوبة.");
        }

        EnsureName(name);
        EnsureYear(year);

        return new ProductEdition(Guid.NewGuid(), productId, name.Trim(), year);
    }

    public void Rename(string name)
    {
        EnsureName(name);
        Name = name.Trim();
    }

    public void SetYear(int? year)
    {
        EnsureYear(year);
        Year = year;
    }

    private static void EnsureName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("اسم الطبعة مطلوب.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException($"اسم الطبعة أطول من {MaxNameLength} حرف.");
        }
    }

    private static void EnsureYear(int? year)
    {
        if (year is null)
        {
            return;
        }

        if (year < MinYear || year > MaxYear)
        {
            throw new DomainException($"السنة لازم تكون بين {MinYear} و {MaxYear}.");
        }
    }
}
