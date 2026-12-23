using AutoCare.Domain;
namespace AutoCare.Application;
public static class BookingRules
{
    // Each job holds a mechanic for one hour.
    public static bool Conflicts(IQueryable<Appointment> all, Appointment a)
    {
        if (a.MechanicId == null || a.Status == AppointmentStatus.Cancelled) return false;
        DateTime from = a.StartsAt.AddHours(-1), to = a.StartsAt.AddHours(1);
        return all.Any(x => x.Id != a.Id && x.MechanicId == a.MechanicId && x.Status != AppointmentStatus.Cancelled && x.StartsAt > from && x.StartsAt < to);
    }
}
