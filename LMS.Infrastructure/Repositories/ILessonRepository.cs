using LMS.Domain.Entities;

namespace LMS.Infrastructure.Repositories;

public interface ILessonRepository
{
    Task<Lesson> AddAsync(Lesson lesson);
    Task<IEnumerable<Lesson>> GetByModuleAsync(int moduleId);
    Task<Lesson?> GetByIdAsync(int id);
    Task UpdateAsync(Lesson lesson);
    Task DeleteAsync(Lesson lesson);
}
