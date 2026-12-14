namespace BookSystem.Domain;

/// <summary>
/// حركة مخزون واحدة. مفيش حركة من غير مستند مصدر: النوع والرقم والبند إجباريين،
/// وده اللي بيخلي كل كمية في المخزون ليها سبب يمكن الرجوع له.
/// </summary>
public sealed class InventoryMovement
{
    public Guid Id { get; }

    public Guid SellableItemId { get; }

    public Guid WarehouseId { get; }

    public InventoryMovementType Type { get; }

    public Quantity Quantity { get; }

    public SourceDocumentType SourceDocumentType { get; }

    public Guid SourceDocumentId { get; }

    public Guid SourceLineId { get; }

    public DocumentStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    private InventoryMovement(
        Guid id,
        Guid sellableItemId,
        Guid warehouseId,
        InventoryMovementType type,
        Quantity quantity,
        SourceDocumentType sourceDocumentType,
        Guid sourceDocumentId,
        Guid sourceLineId,
        DocumentStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        SellableItemId = sellableItemId;
        WarehouseId = warehouseId;
        Type = type;
        Quantity = quantity;
        SourceDocumentType = sourceDocumentType;
        SourceDocumentId = sourceDocumentId;
        SourceLineId = sourceLineId;
        Status = status;
        CreatedAt = createdAt;
    }

    public static InventoryMovement CreateDraft(
        Guid sellableItemId,
        Guid warehouseId,
        InventoryMovementType type,
        Quantity quantity,
        SourceDocumentType sourceDocumentType,
        Guid sourceDocumentId,
        Guid sourceLineId,
        DateTimeOffset? createdAt = null)
    {
        if (sellableItemId == Guid.Empty)
        {
            throw new DomainException("الصنف مطلوب.");
        }

        if (warehouseId == Guid.Empty)
        {
            throw new DomainException("المخزن مطلوب.");
        }

        if (!Enum.IsDefined(type))
        {
            throw new DomainException("نوع الحركة غير معروف.");
        }

        if (!Enum.IsDefined(sourceDocumentType))
        {
            throw new DomainException("نوع المستند المصدر غير معروف.");
        }

        if (quantity.Value <= 0)
        {
            throw new DomainException("كمية الحركة لازم تكون أكبر من صفر.");
        }

        if (sourceDocumentId == Guid.Empty)
        {
            throw new DomainException("رقم المستند المصدر مطلوب.");
        }

        if (sourceLineId == Guid.Empty)
        {
            throw new DomainException("رقم بند المستند مطلوب.");
        }

        return new InventoryMovement(
            Guid.NewGuid(),
            sellableItemId,
            warehouseId,
            type,
            quantity,
            sourceDocumentType,
            sourceDocumentId,
            sourceLineId,
            DocumentStatus.Draft,
            createdAt ?? DateTimeOffset.UtcNow);
    }

    /// <summary>اتجاه الحركة على رصيد المخزون: +1 داخل، -1 خارج.</summary>
    public int Direction => Type switch
    {
        InventoryMovementType.Inbound => 1,
        InventoryMovementType.AdjustmentIncrease => 1,
        InventoryMovementType.Outbound => -1,
        InventoryMovementType.AdjustmentDecrease => -1,
        _ => throw new DomainException("نوع الحركة غير معروف.")
    };

    public void Post()
    {
        if (Status != DocumentStatus.Draft)
        {
            throw new DomainException("مينفعش ترحّل حركة مش في حالة مسودة.");
        }

        Status = DocumentStatus.Posted;
    }

    public void Void()
    {
        if (Status != DocumentStatus.Posted)
        {
            throw new DomainException("مينفعش تلغي حركة مش مرحّلة.");
        }

        Status = DocumentStatus.Voided;
    }
}
