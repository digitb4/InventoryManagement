namespace InventoryManagement.Api.DTOs;

public record CreateProductRequest(
    string Name,
    string Sku,
    string Description,
    decimal Price,
    int InitialQuantity,
    int ReorderLevel,
    string Category);

public record UpdateProductRequest(
    string Name,
    string Description,
    decimal Price,
    string Category);

public record AdjustStockRequest(
    string Type,
    int Quantity,
    string Reference,
    string Notes,
    string PerformedBy);

public record ProductResponse(
    Guid Id,
    string Name,
    string Sku,
    string Description,
    decimal Price,
    int QuantityOnHand,
    int ReorderLevel,
    string Category,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
