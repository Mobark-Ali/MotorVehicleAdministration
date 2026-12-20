namespace MotorVehicleAdministration.Models;

public class Vehicle
{
    public int Id { get; set; }

    public string PlateNumber { get; set; } = string.Empty;

    public int DepartmentId { get; set; }
}