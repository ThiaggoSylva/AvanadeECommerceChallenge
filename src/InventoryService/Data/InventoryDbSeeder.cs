using InventoryService.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Data;

public static class InventoryDbSeeder
{
    public static async Task SeedAsync(InventoryDbContext dbContext)
    {
        if (await dbContext.Products.AnyAsync())
            return;

        dbContext.Products.AddRange(
            new Product
            {
                Name = "Notebook Pro 14",
                Description = "Notebook para produtividade",
                Price = 4500.00m,
                StockQuantity = 10
            },
            new Product
            {
                Name = "Mouse Gamer RGB",
                Description = "Mouse com sensor óptico",
                Price = 199.90m,
                StockQuantity = 50
            },
            new Product
            {
                Name = "Headset USB",
                Description = "Headset com cancelamento de ruído",
                Price = 299.90m,
                StockQuantity = 25
            });

        await dbContext.SaveChangesAsync();
    }
}
