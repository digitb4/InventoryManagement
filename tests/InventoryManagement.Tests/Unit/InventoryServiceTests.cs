using FluentAssertions;
using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Interfaces;
using InventoryManagement.Core.Services;
using Moq;
using Xunit;

namespace InventoryManagement.Tests.Unit;

public class InventoryServiceTests
{
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<IInventoryTransactionRepository> _transactionRepoMock;
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _productRepoMock = new Mock<IProductRepository>();
        _transactionRepoMock = new Mock<IInventoryTransactionRepository>();
        _service = new InventoryService(_productRepoMock.Object, _transactionRepoMock.Object);
    }

    [Fact]
    public async Task CreateProductAsync_WithValidData_ShouldCreateAndReturn()
    {
        _productRepoMock.Setup(r => r.SkuExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _service.CreateProductAsync(
            "Widget", "WDG-001", "desc", 29.99m, 100, 10, "Widgets");

        result.Should().NotBeNull();
        result.Name.Should().Be("Widget");
        _productRepoMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_WithDuplicateSku_ShouldThrow()
    {
        _productRepoMock.Setup(r => r.SkuExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => _service.CreateProductAsync(
            "Widget", "WDG-001", "desc", 29.99m, 100, 10, "Widgets");

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already exists*");
    }

    [Fact]
    public async Task UpdateProductAsync_WithValidData_ShouldUpdate()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        _productRepoMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.UpdateProductAsync(
            product.Id, "Updated Widget", "new desc", 19.99m, "New Cat");

        result.Name.Should().Be("Updated Widget");
        result.Price.Should().Be(19.99m);
        _productRepoMock.Verify(r => r.UpdateAsync(product, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProductAsync_ProductNotFound_ShouldThrow()
    {
        _productRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var act = () => _service.UpdateProductAsync(
            Guid.NewGuid(), "Widget", "desc", 10m, "Cat");

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task AdjustStockAsync_StockIn_ShouldIncreaseQuantity()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        _productRepoMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.AdjustStockAsync(
            product.Id, TransactionType.StockIn, 25, "PO-001", "Restock", "admin");

        result.QuantityOnHand.Should().Be(75);
        _transactionRepoMock.Verify(
            r => r.AddAsync(It.IsAny<InventoryTransaction>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_StockOut_ShouldDecreaseQuantity()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        _productRepoMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.AdjustStockAsync(
            product.Id, TransactionType.StockOut, 20, "SO-001", "Sold", "admin");

        result.QuantityOnHand.Should().Be(30);
    }

    [Fact]
    public async Task AdjustStockAsync_InsufficientStock_ShouldThrow()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 10, 5, "Cat");
        _productRepoMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var act = () => _service.AdjustStockAsync(
            product.Id, TransactionType.StockOut, 20, "SO-001", "Sold", "admin");

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Insufficient stock*");
    }

    [Fact]
    public async Task DeactivateProductAsync_ShouldDeactivate()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");
        _productRepoMock.Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await _service.DeactivateProductAsync(product.Id);

        product.IsActive.Should().BeFalse();
        _productRepoMock.Verify(r => r.UpdateAsync(product, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetLowStockProductsAsync_ShouldDelegateToRepository()
    {
        var products = new List<Product>
        {
            Product.Create("Low Stock Item", "LS-001", "desc", 5m, 2, 10, "Cat")
        };
        _productRepoMock.Setup(r => r.GetLowStockAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _service.GetLowStockProductsAsync();

        result.Should().HaveCount(1);
        result[0].Name.Should().Be("Low Stock Item");
    }

    [Fact]
    public void Constructor_NullProductRepository_ShouldThrow()
    {
        var act = () => new InventoryService(null!, _transactionRepoMock.Object);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_NullTransactionRepository_ShouldThrow()
    {
        var act = () => new InventoryService(_productRepoMock.Object, null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
