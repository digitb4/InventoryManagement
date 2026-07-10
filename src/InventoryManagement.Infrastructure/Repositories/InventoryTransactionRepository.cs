using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Interfaces;
using InventoryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of IInventoryTransactionRepository.
/// </summary>
public class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private readonly InventoryDbContext _context;

    public InventoryTransactionRepository(InventoryDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<IReadOnlyList<InventoryTransaction>> GetByProductIdAsync(
        Guid productId, CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .Where(t => t.ProductId == productId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        InventoryTransaction transaction, CancellationToken cancellationToken = default)
    {
        await _context.Transactions.AddAsync(transaction, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
