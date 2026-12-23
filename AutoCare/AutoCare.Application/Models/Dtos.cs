using System.ComponentModel.DataAnnotations;
using AutoCare.Domain;
namespace AutoCare.Application;
public abstract class Dto { public int Id { get; set; } }
public class CustomerDto : Dto { [Required] public string Name { get; set; } = ""; [Required] public string Phone { get; set; } = ""; [EmailAddress] public string? Email { get; set; } }
public class VehicleDto : Dto { public int CustomerId { get; set; } [Required] public string Registration { get; set; } = ""; [Required] public string Brand { get; set; } = ""; [Required] public string Model { get; set; } = ""; [Range(1900, 2100)] public int Year { get; set; } public string? Vin { get; set; } }
public class MechanicDto : Dto { [Required] public string Name { get; set; } = ""; [Required] public string Specialization { get; set; } = ""; public MechanicStatus Status { get; set; } }
public class AppointmentDto : Dto { public int VehicleId { get; set; } public int? MechanicId { get; set; } public DateTime StartsAt { get; set; } [Required] public string Service { get; set; } = ""; public AppointmentStatus Status { get; set; } }
public class RepairDto : Dto { public int VehicleId { get; set; } public int? MechanicId { get; set; } [Required] public string Description { get; set; } = ""; public string? Parts { get; set; } public RepairStatus Status { get; set; } }
public class InvoiceDto : Dto { public int RepairId { get; set; } public DateTime Date { get; set; } [Range(0, 10000000)] public decimal Labour { get; set; } [Range(0, 10000000)] public decimal PartsCost { get; set; } public PaymentStatus Status { get; set; } public decimal Total => Labour + PartsCost; }
public record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);
public record RegisterRequest([Required] string Name, [Required, EmailAddress] string Email, [Required, MinLength(8)] string Password);
public record AuthResponse(string Name, string Role, string Token);
