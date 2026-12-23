namespace AutoCare.Domain;
public enum Role { Admin, ServiceAdvisor, Mechanic }
public enum MechanicStatus { Available, Busy, OnLeave }
public enum AppointmentStatus { Booked, InProgress, Completed, Cancelled }
public enum RepairStatus { Pending, InProgress, Completed }
public enum PaymentStatus { Unpaid, Paid }
