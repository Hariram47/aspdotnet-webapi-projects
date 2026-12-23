using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[Route("api/repairs")]
public class RepairsController(ICrudService<RepairDto> s) : CrudController<RepairDto>(s) { protected override bool CanWrite => true; }
