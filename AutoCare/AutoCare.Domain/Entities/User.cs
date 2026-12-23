namespace AutoCare.Domain;
public class User : Entity { public string Name { get; set; } = ""; public string Email { get; set; } = ""; public string Hash { get; set; } = ""; public Role Role { get; set; } = Role.Mechanic; }
