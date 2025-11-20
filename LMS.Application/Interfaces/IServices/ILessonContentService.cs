using LMS.Application.DTOs;

namespace LMS.Application.Interfaces.IServices
{
    public interface ILessonContentService
    {
        Task<LessonContentDto> CreateAsync(CreateLessonContentDto dto, FileUploadDto? file = null);
        Task<IEnumerable<LessonContentDto>> GetByLessonAsync(int lessonId);
        Task<LessonContentDto?> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
