namespace InventoryManagement.Core.Entities;

/// <summary>
/// Represents an inventory transaction (stock in/out).
/// </summary>
public class InventoryTransaction
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public TransactionType Type { get; private set; }
    public int Quantity { get; private set; }
    public string Reference { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;

    private InventoryTransaction() { } // EF Core constructor

    public static InventoryTransaction Create(
        Guid productId,
        TransactionType type,
        int quantity,
        string reference,
        string notes,
        string createdBy)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("Product ID is required.", nameof(productId));
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        if (string.IsNullOrWhiteSpace(reference))
            throw new ArgumentException("Reference is required.", nameof(reference));
        if (string.IsNullOrWhiteSpace(createdBy))
            throw new ArgumentException("Creator is required.", nameof(createdBy));

        return new InventoryTransaction
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Type = type,
            Quantity = quantity,
            Reference = reference.Trim(),
            Notes = notes?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = createdBy.Trim()
        };
    }

    public int GetSignedQuantity() => Type == TransactionType.StockIn ? Quantity : -Quantity;
}

public enum TransactionType
{
    StockIn,
    StockOut
}
