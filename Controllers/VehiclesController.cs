using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotorVehicleAdministration.Data;
using MotorVehicleAdministration.DTOs;
using MotorVehicleAdministration.Models;

namespace MotorVehicleAdministration.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VehiclesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public VehiclesController(ApplicationDbContext context)
    {
        _context = context;
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetVehicle(int id)
    {
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
            return NotFound();

        if (User.IsInRole("SuperAdministrator"))
            return Ok(vehicle);

        var departmentClaim =
            User.FindFirst("department_id")?.Value;

        if (!int.TryParse(departmentClaim, out var departmentId))
            return Forbid();

        if (vehicle.DepartmentId != departmentId)
            return Forbid();

        return Ok(vehicle);
    }


    [HttpGet]
    public async Task<IActionResult> GetVehicles()
    {
        //AsQueryable() allows us to build a query dynamically based on the user's role and department.
        var query = _context.Vehicles.AsQueryable();

        if (User.IsInRole("SuperAdministrator"))
        {
            // Super Administrator can see all vehicles.
        }
        else if (User.IsInRole("DepartmentAdministrator"))
        {
            var departmentClaim =
                User.FindFirst("department_id")?.Value;

            if (!int.TryParse(departmentClaim, out var departmentId))
            {
                return Forbid();
            }

            query = query.Where(v =>
                v.DepartmentId == departmentId);
        }
        else
        {
            return Forbid();
        }

        var vehicles = await query.ToListAsync();

        return Ok(vehicles);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVehicle(
        CreateVehicleDto dto)
    {

        var existingVehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.PlateNumber == dto.PlateNumber);

        if (existingVehicle != null)
        {
            return Conflict(new
            {
                message = "Plate number is already registered."
            });
        }

        var isSuperAdmin =
            User.IsInRole("SuperAdministrator");

        var departmentClaim =
            User.FindFirst("department_id")?.Value;

        if (!isSuperAdmin)
        {
            if (!int.TryParse(departmentClaim, out var departmentId))   
                return Forbid();

            if (departmentId != dto.DepartmentId)
                return Forbid();
        }

        var vehicle = new Vehicle
        {
            PlateNumber = dto.PlateNumber,
            DepartmentId = dto.DepartmentId
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier
        )?.Value;

        var auditLog = new AuditLog
        {
            UserId = userId ?? "Unknown",
            Action = "VehicleCreated",
            EntityName = "Vehicle",
            EntityId = vehicle.Id.ToString(),
            Details = $"Vehicle with plate {vehicle.PlateNumber} was created.",
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetVehicle),
            new { id = vehicle.Id },
            vehicle
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateVehicle(
        int id,
        UpdateVehicleDto dto)
    {
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
            return NotFound();

        if (!User.IsInRole("SuperAdministrator"))
        {
            var departmentClaim =
                User.FindFirst("department_id")?.Value;

            if (!int.TryParse(departmentClaim, out var departmentId))
                return Forbid();

            if (vehicle.DepartmentId != departmentId)
                return Forbid();
        }
        
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier
        )?.Value;

        var oldPlateNumber = vehicle.PlateNumber;

        vehicle.PlateNumber = dto.PlateNumber;

        var auditLog = new AuditLog
        {
            UserId = userId ?? "Unknown",
            Action = "VehicleUpdated",
            EntityName = "Vehicle",
            EntityId = vehicle.Id.ToString(),
            Details = $"Vehicle with plate {oldPlateNumber} was updated to {vehicle.PlateNumber}.",
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(auditLog);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdministrator")]
    public async Task<IActionResult> DeleteVehicle(int id)
    {
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
            return NotFound();

        _context.Vehicles.Remove(vehicle);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}