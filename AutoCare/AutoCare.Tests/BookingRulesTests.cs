using AutoCare.Application;
using AutoCare.Domain;
using Xunit;
namespace AutoCare.Tests;
public class BookingRulesTests
{
    [Theory]
    [InlineData(30, 1, true)]
    [InlineData(60, 1, false)]
    [InlineData(30, 2, false)]
    public void Detects_overlapping_jobs(int minutesLater, int mechanic, bool expected)
    {
        var start = new DateTime(2026, 1, 5, 9, 0, 0);
        var booked = new[] { new Appointment { Id = 1, MechanicId = 1, StartsAt = start } };
        var next = new Appointment { MechanicId = mechanic, StartsAt = start.AddMinutes(minutesLater) };
        Assert.Equal(expected, BookingRules.Conflicts(booked.AsQueryable(), next));
    }
}
