using LMS.Application.DTOs;

namespace LMS.Application.Interfaces.IServices;

public interface ICourseService
{
	Task<CourseDto> CreateAsync(CreateCourseDto dto);
	Task<IEnumerable<CourseDto>> GetAllAsync();
	Task<CourseDto?> GetByIdAsync(int id);
	Task UpdateAsync(UpdateCourseDto dto);
	Task DeleteAsync(int id);
}
