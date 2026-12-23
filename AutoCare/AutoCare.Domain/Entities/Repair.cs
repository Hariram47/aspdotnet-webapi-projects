namespace AutoCare.Domain;
public class Repair : Entity { public int VehicleId { get; set; } public int? MechanicId { get; set; } public string Description { get; set; } = ""; public string? Parts { get; set; } public RepairStatus Status { get; set; } }
