using AutoCare.Domain;
using Microsoft.EntityFrameworkCore;
namespace AutoCare.Infrastructure;
public class Db(DbContextOptions<Db> o) : DbContext(o)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Mechanic> Mechanics => Set<Mechanic>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Repair> Repairs => Set<Repair>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(x => x.Email).IsUnique();
        Link<Vehicle, Customer>(b, "CustomerId");
        Link<Appointment, Vehicle>(b, "VehicleId"); Link<Appointment, Mechanic>(b, "MechanicId");
        Link<Repair, Vehicle>(b, "VehicleId"); Link<Repair, Mechanic>(b, "MechanicId");
        Link<Invoice, Repair>(b, "RepairId");
        foreach (var p in new[] { "Labour", "PartsCost" }) b.Entity<Invoice>().Property<decimal>(p).HasPrecision(12, 2);
    }
    static void Link<C, P>(ModelBuilder b, string key) where C : class where P : class =>
        b.Entity<C>().HasOne<P>().WithMany().HasForeignKey(key).OnDelete(DeleteBehavior.Restrict);
}
