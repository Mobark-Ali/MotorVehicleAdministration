using System.ComponentModel.DataAnnotations;

namespace MotorVehicleAdministration.DTOs;

public class UpdateVehicleDto
{
    [Required]
    public string PlateNumber { get; set; } = string.Empty;
}