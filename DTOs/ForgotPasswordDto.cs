using System.ComponentModel.DataAnnotations;

namespace MotorVehicleAdministration.DTOs;

public class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}