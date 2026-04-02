using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SalesService.Data;
using SalesService.Dtos;
using SalesService.Entities;
using Shared.Contracts;
using Shared.Messaging;
using Shared.Results;

namespace SalesService.Services;

public sealed class OrderService
{
    private readonly SalesDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly IRabbitMqPublisher _publisher;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        SalesDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IRabbitMqPublisher publisher,
        ILogger<OrderService> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, string? bearerToken, CancellationToken cancellationToken = default)
    {
        var inventoryBaseUrl = _configuration["Services:InventoryBaseUrl"]
            ?? throw new InvalidOperationException("InventoryBaseUrl não configurado.");

        var client = _httpClientFactory.CreateClient("inventory");

        if (!string.IsNullOrWhiteSpace(bearerToken))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

        foreach (var item in request.Items)
        {
            var response = await client.GetAsync(
                $"{inventoryBaseUrl}/api/products/{item.ProductId}/availability/{item.Quantity}",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException($"Produto {item.ProductId} não encontrado.");

            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException("Falha ao validar estoque no serviço de inventário.");

            var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var result = await JsonSerializer.DeserializeAsync<ApiResponse<StockAvailabilityResult>>(stream, cancellationToken: cancellationToken);

            if (result?.Data?.Available != true)
                throw new InvalidOperationException($"Estoque insuficiente para o produto {item.ProductName}.");
        }

        var order = new Order
        {
            Status = "Confirmed",
            TotalAmount = request.Items.Sum(x => x.UnitPrice * x.Quantity),
            Items = request.Items.Select(x => new OrderItem
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                UnitPrice = x.UnitPrice,
                Quantity = x.Quantity
            }).ToList()
        };

        _dbContext.Orders.Add(order);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var stockEvent = new StockDecrementRequestedEvent
        {
            OrderId = order.Id,
            Items = order.Items.Select(x => new StockDecrementItem
            {
                ProductId = x.ProductId,
                Quantity = x.Quantity
            }).ToList()
        };

        await _publisher.PublishAsync(stockEvent, "sales.order.confirmed", cancellationToken);
        _logger.LogInformation("Pedido {OrderId} criado e evento publicado no RabbitMQ.", order.Id);

        return ToResponse(order);
    }

    public async Task<List<OrderResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(ToResponse).ToList();
    }

    public async Task<OrderResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return order is null ? null : ToResponse(order);
    }

    internal static OrderResponse ToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            Status = order.Status,
            TotalAmount = order.TotalAmount,
            Items = order.Items.Select(x => new OrderItemResponse
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                UnitPrice = x.UnitPrice,
                Quantity = x.Quantity
            }).ToList()
        };
    }
}
