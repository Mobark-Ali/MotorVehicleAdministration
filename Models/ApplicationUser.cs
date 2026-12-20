
using Microsoft.AspNetCore.Identity;

namespace MotorVehicleAdministration.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string EmployeeNumber { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }


}
