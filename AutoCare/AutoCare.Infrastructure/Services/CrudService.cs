using AutoCare.Application;
using AutoCare.Domain;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
namespace AutoCare.Infrastructure;
public class CrudService<TEntity, TDto>(Db db, IMapper mapper) : ICrudService<TDto> where TEntity : Entity where TDto : Dto
{
    protected Db Data => db;
    public async Task<List<TDto>> GetAllAsync() => mapper.Map<List<TDto>>(await db.Set<TEntity>().AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
    public async Task<TDto?> SaveAsync(int id, TDto dto)
    {
        if (id != 0 && !await db.Set<TEntity>().AnyAsync(x => x.Id == id)) return null;
        var entity = mapper.Map<TEntity>(dto);
        entity.Id = id;
        Check(entity);
        db.Update(entity);
        await db.SaveChangesAsync();
        return mapper.Map<TDto>(entity);
    }
    protected virtual void Check(TEntity entity) { }
    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await db.Set<TEntity>().FindAsync(id);
        if (entity == null) return false;
        db.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }
}
public class AppointmentService(Db db, IMapper mapper) : CrudService<Appointment, AppointmentDto>(db, mapper)
{
    protected override void Check(Appointment a)
    {
        if (BookingRules.Conflicts(Data.Appointments, a)) throw new BusinessException("That mechanic already has a job within an hour of this time.");
    }
}
