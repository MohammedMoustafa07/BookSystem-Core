namespace BookSystem.Domain;

/// <summary>
/// الصنف اللي بيتحاسب عليه فعلًا: ليه كود، وليه حركات مخزون، وبيتباع.
/// المخزون نفسه مش متخزن هنا، بيتحسب من حركات المخزون المرحّلة.
/// </summary>
public sealed class SellableItem
{
    public Guid Id { get; }

    public Guid ProductEditionId { get; }

    public ProductCode Code { get; }

    public bool IsActive { get; private set; }

    private SellableItem(Guid id, Guid productEditionId, ProductCode code, bool isActive)
    {
        Id = id;
        ProductEditionId = productEditionId;
        Code = code;
        IsActive = isActive;
    }

    public static SellableItem Create(Guid productEditionId, ProductCode code)
    {
        if (productEditionId == Guid.Empty)
        {
            throw new DomainException("الطبعة مطلوبة.");
        }

        return new SellableItem(Guid.NewGuid(), productEditionId, code, true);
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
