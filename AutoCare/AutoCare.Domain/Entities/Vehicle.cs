namespace AutoCare.Domain;
public class Vehicle : Entity { public int CustomerId { get; set; } public string Registration { get; set; } = ""; public string Brand { get; set; } = ""; public string Model { get; set; } = ""; public int Year { get; set; } public string? Vin { get; set; } }
