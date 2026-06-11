using System.ComponentModel.DataAnnotations;

namespace DeliveryApi.DTOs;

public class AssignCourierDto
{
    [Required] public int CourierId { get; set; }
}