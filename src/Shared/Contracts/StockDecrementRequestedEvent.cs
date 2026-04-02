namespace Shared.Contracts;

public sealed class StockDecrementRequestedEvent
{
    public Guid OrderId { get; set; }
    public List<StockDecrementItem> Items { get; set; } = [];
}

public sealed class StockDecrementItem
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
