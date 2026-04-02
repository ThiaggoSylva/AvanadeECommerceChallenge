using System.ComponentModel.DataAnnotations;

namespace InventoryService.Dtos;

public sealed class UpdateStockRequest
{
    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }
}
