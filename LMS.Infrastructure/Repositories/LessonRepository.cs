using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class LessonRepository : ILessonRepository
{
    private readonly ApplicationDbContext _db;
    public LessonRepository(ApplicationDbContext db) => _db = db;

    public async Task<Lesson> AddAsync(Lesson lesson)
    {
        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync();
        return lesson;
    }

    public async Task<IEnumerable<Lesson>> GetByModuleAsync(int moduleId) =>
        await _db.Lessons.Where(l => l.ModuleId == moduleId).AsNoTracking().ToListAsync();

    public async Task<Lesson?> GetByIdAsync(int id) =>
        await _db.Lessons.Include(l => l.Contents).FirstOrDefaultAsync(l => l.Id == id);

    public async Task UpdateAsync(Lesson lesson)
    {
        _db.Lessons.Update(lesson);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Lesson lesson)
    {
        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
    }
}
