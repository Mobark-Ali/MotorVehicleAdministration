
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MotorVehicleAdministration.Models;

namespace MotorVehicleAdministration.Data;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
{

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

}
