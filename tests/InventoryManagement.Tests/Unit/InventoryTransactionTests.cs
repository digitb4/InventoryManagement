using FluentAssertions;
using InventoryManagement.Core.Entities;
using Xunit;

namespace InventoryManagement.Tests.Unit;

public class InventoryTransactionTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateTransaction()
    {
        var productId = Guid.NewGuid();

        var transaction = InventoryTransaction.Create(
            productId, TransactionType.StockIn, 50, "PO-12345", "Initial stock", "admin");

        transaction.Id.Should().NotBeEmpty();
        transaction.ProductId.Should().Be(productId);
        transaction.Type.Should().Be(TransactionType.StockIn);
        transaction.Quantity.Should().Be(50);
        transaction.Reference.Should().Be("PO-12345");
        transaction.Notes.Should().Be("Initial stock");
        transaction.CreatedBy.Should().Be("admin");
        transaction.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithEmptyProductId_ShouldThrow()
    {
        var act = () => InventoryTransaction.Create(
            Guid.Empty, TransactionType.StockIn, 50, "REF-001", "notes", "admin");

        act.Should().Throw<ArgumentException>().WithMessage("*Product ID*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Create_WithInvalidQuantity_ShouldThrow(int quantity)
    {
        var act = () => InventoryTransaction.Create(
            Guid.NewGuid(), TransactionType.StockIn, quantity, "REF-001", "notes", "admin");

        act.Should().Throw<ArgumentException>().WithMessage("*Quantity*positive*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidReference_ShouldThrow(string? reference)
    {
        var act = () => InventoryTransaction.Create(
            Guid.NewGuid(), TransactionType.StockIn, 50, reference!, "notes", "admin");

        act.Should().Throw<ArgumentException>().WithMessage("*Reference*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidCreatedBy_ShouldThrow(string? createdBy)
    {
        var act = () => InventoryTransaction.Create(
            Guid.NewGuid(), TransactionType.StockIn, 50, "REF-001", "notes", createdBy!);

        act.Should().Throw<ArgumentException>().WithMessage("*Creator*");
    }

    [Fact]
    public void GetSignedQuantity_StockIn_ShouldReturnPositive()
    {
        var transaction = InventoryTransaction.Create(
            Guid.NewGuid(), TransactionType.StockIn, 50, "REF-001", "notes", "admin");

        transaction.GetSignedQuantity().Should().Be(50);
    }

    [Fact]
    public void GetSignedQuantity_StockOut_ShouldReturnNegative()
    {
        var transaction = InventoryTransaction.Create(
            Guid.NewGuid(), TransactionType.StockOut, 30, "REF-001", "notes", "admin");

        transaction.GetSignedQuantity().Should().Be(-30);
    }
}
