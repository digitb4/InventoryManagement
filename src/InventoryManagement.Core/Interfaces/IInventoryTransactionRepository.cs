using InventoryManagement.Core.Entities;

namespace InventoryManagement.Core.Interfaces;

/// <summary>
/// Repository interface for InventoryTransaction aggregate.
/// </summary>
public interface IInventoryTransactionRepository
{
    Task<IReadOnlyList<InventoryTransaction>> GetByProductIdAsync(
        Guid productId, CancellationToken cancellationToken = default);
    Task AddAsync(InventoryTransaction transaction, CancellationToken cancellationToken = default);
}
