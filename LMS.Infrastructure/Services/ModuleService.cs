using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using LMS.Domain.Entities;
using LMS.Infrastructure.Repositories;

namespace LMS.Infrastructure.Services;

public class ModuleService : IModuleService
{
    private readonly IModuleRepository _repo;
    public ModuleService(IModuleRepository repo) => _repo = repo;

    public async Task<ModuleDto> CreateAsync(CreateModuleDto dto)
    {
        var m = new Module
        {
            CourseId = dto.CourseId,
            Title = dto.Title,
            Description = dto.Description,
            Order = dto.Order
        };
        var created = await _repo.AddAsync(m);
        return new ModuleDto(created.Id, created.CourseId, created.Title, created.Description, created.Order);
    }

    public async Task<IEnumerable<ModuleDto>> GetByCourseAsync(int courseId)
    {
        var list = await _repo.GetByCourseAsync(courseId);
        return list.Select(m => new ModuleDto(m.Id, m.CourseId, m.Title, m.Description, m.Order));
    }

    public async Task<ModuleDto?> GetByIdAsync(int id)
    {
        var m = await _repo.GetByIdAsync(id);
        return m is null ? null : new ModuleDto(m.Id, m.CourseId, m.Title, m.Description, m.Order);
    }

    public async Task UpdateAsync(UpdateModuleDto dto)
    {
        var existing = await _repo.GetByIdAsync(dto.Id);
        if (existing == null) throw new KeyNotFoundException("Module not found");
        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.Order = dto.Order;
        await _repo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException("Module not found");
        await _repo.DeleteAsync(existing);
    }
}
