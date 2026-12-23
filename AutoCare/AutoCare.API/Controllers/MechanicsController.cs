using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[Route("api/mechanics")]
public class MechanicsController(ICrudService<MechanicDto> s) : CrudController<MechanicDto>(s);
