using LMS.Domain.Entities;

namespace LMS.Infrastructure.Repositories;

public interface ILessonContentRepository
{
    Task<LessonContent> AddAsync(LessonContent content);
    Task<IEnumerable<LessonContent>> GetByLessonAsync(int lessonId);
    Task<LessonContent?> GetByIdAsync(int id);
    Task DeleteAsync(LessonContent content);
}
