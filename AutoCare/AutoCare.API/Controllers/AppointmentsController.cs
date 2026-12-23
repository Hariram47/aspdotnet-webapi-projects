using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[Route("api/appointments")]
public class AppointmentsController(ICrudService<AppointmentDto> s) : CrudController<AppointmentDto>(s);
