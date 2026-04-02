using InventoryService.Dtos;
using InventoryService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Results;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public sealed class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await _productService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, ApiResponse<ProductResponse>.Ok(product));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        return Ok(ApiResponse<List<ProductResponse>>.Ok(products));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(id, cancellationToken);

        if (product is null)
            return NotFound(ApiResponse<string>.Fail("Produto não encontrado."));

        return Ok(ApiResponse<ProductResponse>.Ok(product));
    }

    [HttpPut("{id:guid}/stock")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStock(Guid id, [FromBody] UpdateStockRequest request, CancellationToken cancellationToken)
    {
        var updated = await _productService.UpdateStockAsync(id, request.StockQuantity, cancellationToken);

        if (!updated)
            return NotFound(ApiResponse<string>.Fail("Produto não encontrado."));

        return Ok(ApiResponse<string>.Ok("OK", "Estoque atualizado com sucesso."));
    }

    [HttpGet("{id:guid}/availability/{quantity:int}")]
    public async Task<IActionResult> CheckAvailability(Guid id, int quantity, CancellationToken cancellationToken)
    {
        var available = await _productService.HasStockAsync(id, quantity, cancellationToken);

        var result = new StockAvailabilityResult
        {
            ProductId = id,
            Quantity = quantity,
            Available = available
        };

        return Ok(ApiResponse<StockAvailabilityResult>.Ok(result));
    }
}
