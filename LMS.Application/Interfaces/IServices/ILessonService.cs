using LMS.Application.DTOs;

namespace LMS.Application.Interfaces.IServices;

public interface ILessonService
{
    Task<LessonDto> CreateAsync(CreateLessonDto dto);
    Task<IEnumerable<LessonDto>> GetByModuleAsync(int moduleId);
    Task<LessonDto?> GetByIdAsync(int id);
    Task UpdateAsync(UpdateLessonDto dto);
    Task DeleteAsync(int id);
}
