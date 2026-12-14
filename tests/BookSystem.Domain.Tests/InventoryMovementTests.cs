using BookSystem.Domain;

namespace BookSystem.Domain.Tests;

public class InventoryMovementTests
{
    private static readonly Guid ItemId = Guid.NewGuid();
    private static readonly Guid WarehouseId = Guid.NewGuid();
    private static readonly Guid DocumentId = Guid.NewGuid();
    private static readonly Guid LineId = Guid.NewGuid();

    private static InventoryMovement CreateDraft(
        InventoryMovementType type = InventoryMovementType.Inbound,
        long quantity = 10) =>
        InventoryMovement.CreateDraft(
            ItemId,
            WarehouseId,
            type,
            Quantity.From(quantity),
            SourceDocumentType.PurchaseReceipt,
            DocumentId,
            LineId);

    [Fact]
    public void CreateDraft_StartsAsDraft()
    {
        Assert.Equal(DocumentStatus.Draft, CreateDraft().Status);
    }

    [Fact]
    public void CreateDraft_RequiresSourceDocument()
    {
        Assert.Throws<DomainException>(() => InventoryMovement.CreateDraft(
            ItemId,
            WarehouseId,
            InventoryMovementType.Inbound,
            Quantity.From(1),
            SourceDocumentType.PurchaseReceipt,
            Guid.Empty,
            LineId));
    }

    [Fact]
    public void CreateDraft_RequiresSourceLine()
    {
        Assert.Throws<DomainException>(() => InventoryMovement.CreateDraft(
            ItemId,
            WarehouseId,
            InventoryMovementType.Inbound,
            Quantity.From(1),
            SourceDocumentType.PurchaseReceipt,
            DocumentId,
            Guid.Empty));
    }

    [Fact]
    public void CreateDraft_RequiresWarehouse()
    {
        Assert.Throws<DomainException>(() => InventoryMovement.CreateDraft(
            ItemId,
            Guid.Empty,
            InventoryMovementType.Inbound,
            Quantity.From(1),
            SourceDocumentType.PurchaseReceipt,
            DocumentId,
            LineId));
    }

    [Fact]
    public void CreateDraft_RequiresItem()
    {
        Assert.Throws<DomainException>(() => InventoryMovement.CreateDraft(
            Guid.Empty,
            WarehouseId,
            InventoryMovementType.Inbound,
            Quantity.From(1),
            SourceDocumentType.PurchaseReceipt,
            DocumentId,
            LineId));
    }

    [Fact]
    public void CreateDraft_RejectsZeroQuantity()
    {
        Assert.Throws<DomainException>(() => InventoryMovement.CreateDraft(
            ItemId,
            WarehouseId,
            InventoryMovementType.Inbound,
            Quantity.Zero,
            SourceDocumentType.PurchaseReceipt,
            DocumentId,
            LineId));
    }

    [Fact]
    public void Direction_MatchesMovementType()
    {
        Assert.Equal(1, CreateDraft(InventoryMovementType.Inbound).Direction);
        Assert.Equal(1, CreateDraft(InventoryMovementType.AdjustmentIncrease).Direction);
        Assert.Equal(-1, CreateDraft(InventoryMovementType.Outbound).Direction);
        Assert.Equal(-1, CreateDraft(InventoryMovementType.AdjustmentDecrease).Direction);
    }

    [Fact]
    public void Post_MovesDraftToPosted()
    {
        InventoryMovement movement = CreateDraft();

        movement.Post();

        Assert.Equal(DocumentStatus.Posted, movement.Status);
    }

    [Fact]
    public void Post_RejectsAlreadyPosted()
    {
        InventoryMovement movement = CreateDraft();
        movement.Post();

        Assert.Throws<DomainException>(movement.Post);
    }

    [Fact]
    public void Void_RequiresPosted()
    {
        InventoryMovement movement = CreateDraft();

        Assert.Throws<DomainException>(movement.Void);
    }

    [Fact]
    public void Void_MovesPostedToVoided()
    {
        InventoryMovement movement = CreateDraft();
        movement.Post();

        movement.Void();

        Assert.Equal(DocumentStatus.Voided, movement.Status);
    }

    [Fact]
    public void Void_RejectsAlreadyVoided()
    {
        InventoryMovement movement = CreateDraft();
        movement.Post();
        movement.Void();

        Assert.Throws<DomainException>(movement.Void);
    }
}
