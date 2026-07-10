using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Api.DTOs;
using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Services;

namespace InventoryManagement.Api.Controllers;

/// <summary>
/// Controller for inventory product operations.
/// Delegates all business logic to the InventoryService (proper layering).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly InventoryService _inventoryService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(InventoryService inventoryService, ILogger<ProductsController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    /// <summary>
    /// Get all active products.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await _inventoryService.GetAllProductsAsync(cancellationToken);
        var response = products.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Get a product by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _inventoryService.GetProductAsync(id, cancellationToken);
        if (product is null)
            return NotFound(new { message = $"Product with ID '{id}' not found." });

        return Ok(MapToResponse(product));
    }

    /// <summary>
    /// Create a new product.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _inventoryService.CreateProductAsync(
                request.Name, request.Sku, request.Description,
                request.Price, request.InitialQuantity,
                request.ReorderLevel, request.Category, cancellationToken);

            var response = MapToResponse(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update product details.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _inventoryService.UpdateProductAsync(
                id, request.Name, request.Description, request.Price,
                request.Category, cancellationToken);

            return Ok(MapToResponse(product));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Adjust stock level (stock in / stock out).
    /// </summary>
    [HttpPost("{id:guid}/stock")]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AdjustStock(
        Guid id, [FromBody] AdjustStockRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var transactionType = Enum.Parse<TransactionType>(request.Type);
            var product = await _inventoryService.AdjustStockAsync(
                id, transactionType, request.Quantity,
                request.Reference, request.Notes, request.PerformedBy, cancellationToken);

            return Ok(MapToResponse(product));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get products with low stock.
    /// </summary>
    [HttpGet("low-stock")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLowStock(CancellationToken cancellationToken)
    {
        var products = await _inventoryService.GetLowStockProductsAsync(cancellationToken);
        var response = products.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Deactivate a product.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _inventoryService.DeactivateProductAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse(
            product.Id, product.Name, product.Sku, product.Description,
            product.Price, product.QuantityOnHand, product.ReorderLevel,
            product.Category, product.IsActive, product.CreatedAt, product.UpdatedAt);
    }
}
