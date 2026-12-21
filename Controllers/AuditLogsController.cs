using MotorVehicleAdministration.Models;
using MotorVehicleAdministration.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdministrator")]
public class AuditLogsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AuditLogsController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<IActionResult> GetAuditLogs()
    {
        var auditLogs = await _context.AuditLogs.OrderByDescending(a => a.CreatedAt).ToListAsync();
        return Ok(auditLogs);

    }
}