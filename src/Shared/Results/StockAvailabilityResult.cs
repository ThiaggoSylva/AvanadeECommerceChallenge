namespace Shared.Results;

public sealed class StockAvailabilityResult
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public bool Available { get; set; }
}
