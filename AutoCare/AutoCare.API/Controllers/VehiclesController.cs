using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[Route("api/vehicles")]
public class VehiclesController(ICrudService<VehicleDto> s) : CrudController<VehicleDto>(s);
