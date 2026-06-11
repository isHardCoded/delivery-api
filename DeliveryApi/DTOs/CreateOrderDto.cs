using System.ComponentModel.DataAnnotations;

namespace DeliveryApi.DTOs;

public class CreateOrderDto
{
    [Required] public int CustomerId { get; set; }
    [Required] public List<CreateOrderItemDto> Items { get; set; }
}