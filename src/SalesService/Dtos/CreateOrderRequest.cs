using System.ComponentModel.DataAnnotations;

namespace SalesService.Dtos;

public sealed class CreateOrderRequest
{
    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}
