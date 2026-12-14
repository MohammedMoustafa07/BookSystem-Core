namespace BookSystem.Domain;

/// <summary>
/// المادة أو الكتاب كفكرة تنظيمية. مالهاش كود وملهاش مخزون بنفسها،
/// لأن الكود والمخزون بيبقوا على الصنف القابل للبيع (SellableItem).
/// </summary>
public sealed class Product
{
    public const int MaxNameLength = 200;

    public Guid Id { get; }

    public string Name { get; private set; }

    public bool IsActive { get; private set; }

    private Product(Guid id, string name, bool isActive)
    {
        Id = id;
        Name = name;
        IsActive = isActive;
    }

    public static Product Create(string name)
    {
        EnsureName(name);
        return new Product(Guid.NewGuid(), name.Trim(), true);
    }

    public static Product Rehydrate(Guid id, string name, bool isActive)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("رقم المادة مطلوب.");
        }

        EnsureName(name);
        return new Product(id, name.Trim(), isActive);
    }

    public void Rename(string name)
    {
        EnsureName(name);
        Name = name.Trim();
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;

    private static void EnsureName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("اسم المادة مطلوب.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException($"اسم المادة أطول من {MaxNameLength} حرف.");
        }
    }
}
