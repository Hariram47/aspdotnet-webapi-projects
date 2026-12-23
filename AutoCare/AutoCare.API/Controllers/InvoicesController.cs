using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[Route("api/invoices")]
public class InvoicesController(ICrudService<InvoiceDto> s) : CrudController<InvoiceDto>(s);
