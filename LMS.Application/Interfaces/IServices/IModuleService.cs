using LMS.Application.DTOs;

namespace LMS.Application.Interfaces.IServices;

public interface IModuleService
{
    Task<ModuleDto> CreateAsync(CreateModuleDto dto);
    Task<IEnumerable<ModuleDto>> GetByCourseAsync(int courseId);
    Task<ModuleDto?> GetByIdAsync(int id);
    Task UpdateAsync(UpdateModuleDto dto);
    Task DeleteAsync(int id);
}
