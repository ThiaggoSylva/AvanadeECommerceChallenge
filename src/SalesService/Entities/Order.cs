namespace SalesService.Entities;

public sealed class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Confirmed";
    public decimal TotalAmount { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}
