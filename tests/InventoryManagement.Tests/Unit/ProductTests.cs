using FluentAssertions;
using InventoryManagement.Core.Entities;
using Xunit;

namespace InventoryManagement.Tests.Unit;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        // Act
        var product = Product.Create("Widget", "WDG-001", "A fine widget", 29.99m, 100, 10, "Widgets");

        // Assert
        product.Id.Should().NotBeEmpty();
        product.Name.Should().Be("Widget");
        product.Sku.Should().Be("WDG-001");
        product.Price.Should().Be(29.99m);
        product.QuantityOnHand.Should().Be(100);
        product.ReorderLevel.Should().Be(10);
        product.Category.Should().Be("Widgets");
        product.IsActive.Should().BeTrue();
        product.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrow(string? name)
    {
        // Act & Assert
        var act = () => Product.Create(name!, "SKU-001", "desc", 10m, 1, 1, "Cat");
        act.Should().Throw<ArgumentException>().WithMessage("*name*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithInvalidSku_ShouldThrow(string? sku)
    {
        var act = () => Product.Create("Name", sku!, "desc", 10m, 1, 1, "Cat");
        act.Should().Throw<ArgumentException>().WithMessage("*SKU*");
    }

    [Fact]
    public void Create_WithNegativePrice_ShouldThrow()
    {
        var act = () => Product.Create("Name", "SKU-001", "desc", -5m, 1, 1, "Cat");
        act.Should().Throw<ArgumentException>().WithMessage("*Price*negative*");
    }

    [Fact]
    public void Create_WithNegativeQuantity_ShouldThrow()
    {
        var act = () => Product.Create("Name", "SKU-001", "desc", 10m, -1, 1, "Cat");
        act.Should().Throw<ArgumentException>().WithMessage("*Quantity*negative*");
    }

    [Fact]
    public void AdjustStock_Increase_ShouldUpdateQuantity()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");

        product.AdjustStock(25);

        product.QuantityOnHand.Should().Be(75);
        product.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void AdjustStock_Decrease_ShouldUpdateQuantity()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");

        product.AdjustStock(-30);

        product.QuantityOnHand.Should().Be(20);
    }

    [Fact]
    public void AdjustStock_InsufficientStock_ShouldThrow()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 10, 5, "Cat");

        var act = () => product.AdjustStock(-15);

        act.Should().Throw<InvalidOperationException>().WithMessage("*Insufficient stock*");
    }

    [Fact]
    public void Deactivate_ShouldSetInactive()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");

        product.Deactivate();

        product.IsActive.Should().BeFalse();
        product.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void NeedsReorder_WhenBelowLevel_ShouldReturnTrue()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 5, 10, "Cat");

        product.NeedsReorder().Should().BeTrue();
    }

    [Fact]
    public void NeedsReorder_WhenAboveLevel_ShouldReturnFalse()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");

        product.NeedsReorder().Should().BeFalse();
    }

    [Fact]
    public void NeedsReorder_WhenInactive_ShouldReturnFalse()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 5, 10, "Cat");
        product.Deactivate();

        product.NeedsReorder().Should().BeFalse();
    }

    [Fact]
    public void UpdateDetails_WithValidData_ShouldUpdate()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");

        product.UpdateDetails("New Widget", "New desc", 19.99m, "New Cat");

        product.Name.Should().Be("New Widget");
        product.Description.Should().Be("New desc");
        product.Price.Should().Be(19.99m);
        product.Category.Should().Be("New Cat");
    }

    [Fact]
    public void UpdateDetails_WithNegativePrice_ShouldThrow()
    {
        var product = Product.Create("Widget", "WDG-001", "desc", 10m, 50, 10, "Cat");

        var act = () => product.UpdateDetails("Widget", "desc", -1m, "Cat");

        act.Should().Throw<ArgumentException>().WithMessage("*Price*negative*");
    }

    [Fact]
    public void Create_SkuIsNormalized_ToUpperCase()
    {
        var product = Product.Create("Widget", "wdg-001", "desc", 10m, 50, 10, "Cat");

        product.Sku.Should().Be("WDG-001");
    }
}
