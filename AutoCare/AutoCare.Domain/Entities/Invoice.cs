namespace AutoCare.Domain;
public class Invoice : Entity { public int RepairId { get; set; } public DateTime Date { get; set; } public decimal Labour { get; set; } public decimal PartsCost { get; set; } public PaymentStatus Status { get; set; } public decimal Total => Labour + PartsCost; }
