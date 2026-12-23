using AutoMapper;
using AutoCare.Domain;
namespace AutoCare.Application;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<Vehicle, VehicleDto>().ReverseMap();
        CreateMap<Mechanic, MechanicDto>().ReverseMap();
        CreateMap<Appointment, AppointmentDto>().ReverseMap();
        CreateMap<Repair, RepairDto>().ReverseMap();
        CreateMap<Invoice, InvoiceDto>().ReverseMap();
    }
}
