using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SalesService.Data;
using SalesService.Dtos;
using SalesService.Services;
using SalesService.Tests.Fakes;
using Shared.Results;

namespace SalesService.Tests;

public sealed class OrderServiceTests
{
    private static SalesDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SalesDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_Should_Create_Order_When_Stock_Is_Available()
    {
        await using var dbContext = CreateContext();

        var productId = Guid.NewGuid();

        var httpHandler = new FakeHttpMessageHandler(_ =>
            FakeHttpMessageHandler.OkJson(
                ApiResponse<StockAvailabilityResult>.Ok(
                    new StockAvailabilityResult
                    {
                        ProductId = productId,
                        Quantity = 2,
                        Available = true
                    })));

        var httpClient = new HttpClient(httpHandler);
        var httpClientFactory = new FakeHttpClientFactory(httpClient);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Services:InventoryBaseUrl"] = "http://inventory"
            })
            .Build();

        var publisher = new FakeRabbitMqPublisher();

        var service = new OrderService(
            dbContext,
            httpClientFactory,
            configuration,
            publisher,
            NullLogger<OrderService>.Instance);

        var request = new CreateOrderRequest
        {
            Items =
            [
                new CreateOrderItemRequest
                {
                    ProductId = productId,
                    ProductName = "Teclado",
                    UnitPrice = 200m,
                    Quantity = 2
                }
            ]
        };

        var result = await service.CreateAsync(request, null);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(400m, result.TotalAmount);
        Assert.Single(result.Items);
        Assert.Equal(1, publisher.PublishCount);
    }
}
