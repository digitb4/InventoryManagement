namespace InventoryManagement.Core.Entities;

/// <summary>
/// Represents a product in the inventory system.
/// </summary>
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int QuantityOnHand { get; private set; }
    public int ReorderLevel { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Product() { } // EF Core constructor

    public static Product Create(
        string name,
        string sku,
        string description,
        decimal price,
        int initialQuantity,
        int reorderLevel,
        string category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.", nameof(sku));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));
        if (initialQuantity < 0)
            throw new ArgumentException("Quantity cannot be negative.", nameof(initialQuantity));
        if (reorderLevel < 0)
            throw new ArgumentException("Reorder level cannot be negative.", nameof(reorderLevel));

        return new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Sku = sku.Trim().ToUpperInvariant(),
            Description = description?.Trim() ?? string.Empty,
            Price = price,
            QuantityOnHand = initialQuantity,
            ReorderLevel = reorderLevel,
            Category = category?.Trim() ?? "Uncategorized",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateDetails(string name, string description, decimal price, string category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Price = price;
        Category = category?.Trim() ?? Category;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AdjustStock(int quantityChange)
    {
        var newQuantity = QuantityOnHand + quantityChange;
        if (newQuantity < 0)
            throw new InvalidOperationException(
                $"Insufficient stock. Current: {QuantityOnHand}, Requested change: {quantityChange}");

        QuantityOnHand = newQuantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool NeedsReorder() => IsActive && QuantityOnHand <= ReorderLevel;
}
