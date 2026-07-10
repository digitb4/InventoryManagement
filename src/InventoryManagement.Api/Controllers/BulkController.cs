using Microsoft.AspNetCore.Mvc;
using InventoryManagement.Api.DTOs;
using InventoryManagement.Core.Services;

namespace InventoryManagement.Api.Controllers;

/// <summary>
/// Controller for bulk inventory operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BulkController : ControllerBase
{
    private readonly InventoryService _inventoryService;
    private readonly ILogger<BulkController> _logger;

    public BulkController(InventoryService inventoryService, ILogger<BulkController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    /// <summary>
    /// Bulk create products from a list.
    /// </summary>
    [HttpPost("products")]
    [ProducesResponseType(typeof(BulkImportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> BulkCreateProducts(
        [FromBody] List<CreateProductRequest> requests, CancellationToken cancellationToken)
    {
        if (requests == null || requests.Count == 0)
            return BadRequest(new { message = "Request list cannot be empty." });

        if (requests.Count > 100)
            return BadRequest(new { message = "Maximum 100 products per bulk import." });

        var created = 0;
        var errors = new List<string>();

        foreach (var request in requests)
        {
            try
            {
                await _inventoryService.CreateProductAsync(
                    request.Name, request.Sku, request.Description,
                    request.Price, request.InitialQuantity,
                    request.ReorderLevel, request.Category, cancellationToken);
                created++;
            }
            catch (Exception ex)
            {
                errors.Add($"SKU '{request.Sku}': {ex.Message}");
            }
        }

        return Ok(new BulkImportResponse(created, errors.Count, errors));
    }
}

public record BulkImportResponse(int Created, int Failed, List<string> Errors);
