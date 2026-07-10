using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Interfaces;

namespace InventoryManagement.Core.Services;

/// <summary>
/// Domain service for inventory operations.
/// Orchestrates product and transaction repositories.
/// </summary>
public class InventoryService
{
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _transactionRepository;

    public InventoryService(
        IProductRepository productRepository,
        IInventoryTransactionRepository transactionRepository)
    {
        _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
    }

    public async Task<Product> CreateProductAsync(
        string name, string sku, string description,
        decimal price, int initialQuantity, int reorderLevel,
        string category, CancellationToken cancellationToken = default)
    {
        if (await _productRepository.SkuExistsAsync(sku, cancellationToken))
            throw new InvalidOperationException($"A product with SKU '{sku}' already exists.");

        var product = Product.Create(name, sku, description, price, initialQuantity, reorderLevel, category);
        await _productRepository.AddAsync(product, cancellationToken);
        return product;
    }

    public async Task<Product> UpdateProductAsync(
        Guid productId, string name, string description,
        decimal price, string category, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with ID '{productId}' not found.");

        product.UpdateDetails(name, description, price, category);
        await _productRepository.UpdateAsync(product, cancellationToken);
        return product;
    }

    public async Task<Product> AdjustStockAsync(
        Guid productId, TransactionType type, int quantity,
        string reference, string notes, string performedBy,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with ID '{productId}' not found.");

        var transaction = InventoryTransaction.Create(productId, type, quantity, reference, notes, performedBy);
        product.AdjustStock(transaction.GetSignedQuantity());

        await _transactionRepository.AddAsync(transaction, cancellationToken);
        await _productRepository.UpdateAsync(product, cancellationToken);

        return product;
    }

    public async Task<IReadOnlyList<Product>> GetLowStockProductsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _productRepository.GetLowStockAsync(cancellationToken);
    }

    public async Task<Product?> GetProductAsync(
        Guid productId, CancellationToken cancellationToken = default)
    {
        return await _productRepository.GetByIdAsync(productId, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetAllProductsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _productRepository.GetAllAsync(cancellationToken);
    }

    public async Task DeactivateProductAsync(
        Guid productId, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken)
            ?? throw new KeyNotFoundException($"Product with ID '{productId}' not found.");

        product.Deactivate();
        await _productRepository.UpdateAsync(product, cancellationToken);
    }
}
