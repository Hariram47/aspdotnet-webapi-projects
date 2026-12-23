using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[Route("api/customers")]
public class CustomersController(ICrudService<CustomerDto> s) : CrudController<CustomerDto>(s);
