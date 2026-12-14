namespace BookSystem.Domain;

/// <summary>حالة المستند المحاسبي أو المخزني.</summary>
public enum DocumentStatus
{
    Draft = 0,
    Posted = 1,
    Voided = 2
}

/// <summary>نوع حركة المخزون، واتجاهها على الرصيد.</summary>
public enum InventoryMovementType
{
    Inbound = 0,
    Outbound = 1,
    AdjustmentIncrease = 2,
    AdjustmentDecrease = 3
}

/// <summary>نوع المستند اللي حركة المخزون جاية منه. مفيش حركة بدون مستند.</summary>
public enum SourceDocumentType
{
    PurchaseReceipt = 0,
    SalesInvoice = 1,
    StockAdjustment = 2,
    StockTransfer = 3,
    ReturnNote = 4
}
