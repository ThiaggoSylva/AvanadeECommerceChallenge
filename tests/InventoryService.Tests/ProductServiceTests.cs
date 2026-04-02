using InventoryService.Data;
using InventoryService.Dtos;
using InventoryService.Services;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Tests;

public sealed class ProductServiceTests
{
    private static InventoryDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new InventoryDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_Should_Create_Product()
    {
        await using var dbContext = CreateContext();
        var service = new ProductService(dbContext);

        var request = new CreateProductRequest
        {
            Name = "Produto Teste",
            Description = "Descrição",
            Price = 99.90m,
            StockQuantity = 7
        };

        var result = await service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Produto Teste", result.Name);
        Assert.Equal(7, result.StockQuantity);
    }

    [Fact]
    public async Task DecrementStockAsync_Should_Reduce_Stock()
    {
        await using var dbContext = CreateContext();
        var service = new ProductService(dbContext);

        var created = await service.CreateAsync(new CreateProductRequest
        {
            Name = "Mouse",
            Description = "USB",
            Price = 50m,
            StockQuantity = 10
        });

        var updated = await service.DecrementStockAsync(created.Id, 3);
        var product = await service.GetByIdAsync(created.Id);

        Assert.True(updated);
        Assert.NotNull(product);
        Assert.Equal(7, product!.StockQuantity);
    }
}
