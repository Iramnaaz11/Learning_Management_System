using LMS.Domain.Entities;

namespace LMS.Infrastructure.Repositories;

public interface ICourseRepository
{
    Task<Course> AddAsync(Course course);
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task UpdateAsync(Course course);
    Task DeleteAsync(Course course);
}
