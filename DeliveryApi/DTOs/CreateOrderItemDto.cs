using System.ComponentModel.DataAnnotations;

namespace DeliveryApi.DTOs;

public class CreateOrderItemDto
{
    [Required] public string ProductName { get; set; } = "";
    [Required] [Range(1, 100)] public int Quantity { get; set; }
}