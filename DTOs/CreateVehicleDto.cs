using System.ComponentModel.DataAnnotations;

namespace MotorVehicleAdministration.DTOs;

public class CreateVehicleDto
{
    [Required]
    public string PlateNumber { get; set; } = string.Empty;

    [Required]
    public int DepartmentId { get; set; }
}