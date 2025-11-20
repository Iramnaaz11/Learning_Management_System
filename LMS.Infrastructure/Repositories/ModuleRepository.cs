using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class ModuleRepository : IModuleRepository
{
    private readonly ApplicationDbContext _db;
    public ModuleRepository(ApplicationDbContext db) => _db = db;

    public async Task<Module> AddAsync(Module m)
    {
        _db.Modules.Add(m);
        await _db.SaveChangesAsync();
        return m;
    }

    public async Task<IEnumerable<Module>> GetByCourseAsync(int courseId) =>
        await _db.Modules.Where(x => x.CourseId == courseId).AsNoTracking().ToListAsync();

    public async Task<Module?> GetByIdAsync(int id) =>
        await _db.Modules.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == id);

    public async Task UpdateAsync(Module m)
    {
        _db.Modules.Update(m);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Module m)
    {
        _db.Modules.Remove(m);
        await _db.SaveChangesAsync();
    }
}
