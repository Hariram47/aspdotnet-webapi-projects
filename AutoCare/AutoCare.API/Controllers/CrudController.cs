using AutoCare.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace AutoCare.API.Controllers;
[ApiController, Authorize]
public abstract class CrudController<TDto>(ICrudService<TDto> service) : ControllerBase where TDto : Dto
{
    protected virtual bool CanWrite => User.IsInRole("Admin") || User.IsInRole("ServiceAdvisor");
    [HttpGet] public async Task<ActionResult<List<TDto>>> Get() => await service.GetAllAsync();
    [HttpPost] public Task<ActionResult<TDto>> Create(TDto dto) => Save(0, dto);
    [HttpPut("{id:int}")] public Task<ActionResult<TDto>> Update(int id, TDto dto) => Save(id, dto);
    [HttpDelete("{id:int}"), Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id) => await service.DeleteAsync(id) ? NoContent() : NotFound();
    async Task<ActionResult<TDto>> Save(int id, TDto dto)
    {
        if (!CanWrite) return Forbid();
        var saved = await service.SaveAsync(id, dto);
        return saved == null ? NotFound() : saved;
    }
}
