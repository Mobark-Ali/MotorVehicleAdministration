using Microsoft.AspNetCore.Authorization;

namespace MotorVehicleAdministration.Authorization;

public class SameDepartmentRequirement
    : IAuthorizationRequirement
{
}