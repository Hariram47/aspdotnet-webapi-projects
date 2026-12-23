namespace AutoCare.Domain;
public class Appointment : Entity { public int VehicleId { get; set; } public int? MechanicId { get; set; } public DateTime StartsAt { get; set; } public string Service { get; set; } = ""; public AppointmentStatus Status { get; set; } }
