using FluentAssertions;
using InventoryManagement.Core.Entities;
using InventoryManagement.Infrastructure.Data;
using InventoryManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InventoryManagement.Tests.Integration;

public class ProductRepositoryTests : IDisposable
{
    private readonly InventoryDbContext _context;
    private readonly ProductRepository _repository;

    public ProductRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new InventoryDbContext(options);
        _repository = new ProductRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistProduct()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 29.99m, 100, 10, "Widgets");

        await _repository.AddAsync(product);

        var retrieved = await _repository.GetByIdAsync(product.Id);
        retrieved.Should().NotBeNull();
        retrieved!.Name.Should().Be("Widget");
        retrieved.Sku.Should().Be("WDG-001");
    }

    [Fact]
    public async Task GetBySkuAsync_ShouldFindProduct()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 29.99m, 100, 10, "Widgets");
        await _repository.AddAsync(product);

        var retrieved = await _repository.GetBySkuAsync("wdg-001"); // case-insensitive lookup

        retrieved.Should().NotBeNull();
        retrieved!.Id.Should().Be(product.Id);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnOnlyActiveProducts()
    {
        var active = Product.Create("Active", "ACT-001", "desc", 10m, 50, 5, "Cat");
        var inactive = Product.Create("Inactive", "INA-001", "desc", 10m, 50, 5, "Cat");
        inactive.Deactivate();

        await _repository.AddAsync(active);
        await _repository.AddAsync(inactive);

        var results = await _repository.GetAllAsync();

        results.Should().HaveCount(1);
        results[0].Name.Should().Be("Active");
    }

    [Fact]
    public async Task GetLowStockAsync_ShouldReturnProductsBelowReorderLevel()
    {
        var lowStock = Product.Create("Low", "LOW-001", "desc", 10m, 3, 10, "Cat");
        var normalStock = Product.Create("Normal", "NRM-001", "desc", 10m, 50, 10, "Cat");

        await _repository.AddAsync(lowStock);
        await _repository.AddAsync(normalStock);

        var results = await _repository.GetLowStockAsync();

        results.Should().HaveCount(1);
        results[0].Sku.Should().Be("LOW-001");
    }

    [Fact]
    public async Task UpdateAsync_ShouldPersistChanges()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        await _repository.AddAsync(product);

        product.UpdateDetails("Updated Widget", "new desc", 19.99m, "New Cat");
        await _repository.UpdateAsync(product);

        var retrieved = await _repository.GetByIdAsync(product.Id);
        retrieved!.Name.Should().Be("Updated Widget");
        retrieved.Price.Should().Be(19.99m);
    }

    [Fact]
    public async Task ExistsAsync_WhenExists_ShouldReturnTrue()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        await _repository.AddAsync(product);

        var exists = await _repository.ExistsAsync(product.Id);

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsAsync_WhenNotExists_ShouldReturnFalse()
    {
        var exists = await _repository.ExistsAsync(Guid.NewGuid());

        exists.Should().BeFalse();
    }

    [Fact]
    public async Task SkuExistsAsync_WhenExists_ShouldReturnTrue()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        await _repository.AddAsync(product);

        var exists = await _repository.SkuExistsAsync("WDG-001");

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task GetByCategoryAsync_ShouldFilterByCategory()
    {
        var widget = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Widgets");
        var gadget = Product.Create("Gadget", "GDG-001", "desc", 20m, 30, 5, "Gadgets");

        await _repository.AddAsync(widget);
        await _repository.AddAsync(gadget);

        var results = await _repository.GetByCategoryAsync("Widgets");

        results.Should().HaveCount(1);
        results[0].Category.Should().Be("Widgets");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
