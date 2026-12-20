using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using MotorVehicleAdministration.Models;

namespace MotorVehicleAdministration.Authorization;

public class SameDepartmentHandler
    : AuthorizationHandler<SameDepartmentRequirement, Vehicle>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        SameDepartmentRequirement requirement,
        Vehicle vehicle)
    {
        var departmentClaim = context.User.FindFirst("department_id");

        if (departmentClaim != null &&
            departmentClaim.Value == vehicle.DepartmentId.ToString())
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}