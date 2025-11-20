using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly ApplicationDbContext _db;
    public CourseRepository(ApplicationDbContext db) => _db = db;

    public async Task<Course> AddAsync(Course course)
    {
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();
        return course;
    }

    public async Task<IEnumerable<Course>> GetAllAsync() =>
        await _db.Courses.AsNoTracking().ToListAsync();

    public async Task<Course?> GetByIdAsync(int id) =>
        await _db.Courses
            .Include(c => c.Modules)
            .ThenInclude(m => m.Lessons)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task UpdateAsync(Course course)
    {
        _db.Courses.Update(course);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Course course)
    {
        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
    }
}
