using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class LessonContentRepository : ILessonContentRepository
{
    private readonly ApplicationDbContext _db;
    public LessonContentRepository(ApplicationDbContext db) => _db = db;

    public async Task<LessonContent> AddAsync(LessonContent content)
    {
        _db.LessonContents.Add(content);
        await _db.SaveChangesAsync();
        return content;
    }

    public async Task<IEnumerable<LessonContent>> GetByLessonAsync(int lessonId) =>
        await _db.LessonContents.Where(c => c.LessonId == lessonId).AsNoTracking().ToListAsync();

    public async Task<LessonContent?> GetByIdAsync(int id) =>
        await _db.LessonContents.FirstOrDefaultAsync(c => c.Id == id);

    public async Task DeleteAsync(LessonContent content)
    {
        _db.LessonContents.Remove(content);
        await _db.SaveChangesAsync();
    }
}
