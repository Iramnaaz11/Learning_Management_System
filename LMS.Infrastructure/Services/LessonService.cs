using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using LMS.Domain.Entities;
using LMS.Infrastructure.Repositories;

namespace LMS.Infrastructure.Services;

public class LessonService : ILessonService
{
    private readonly ILessonRepository _repo;
    public LessonService(ILessonRepository repo) => _repo = repo;

    public async Task<LessonDto> CreateAsync(CreateLessonDto dto)
    {
        var l = new Lesson
        {
            ModuleId = dto.ModuleId,
            Title = dto.Title,
            Content = dto.Content,
            Order = dto.Order
        };
        var created = await _repo.AddAsync(l);
        return new LessonDto(created.Id, created.ModuleId, created.Title, created.Content, created.Order);
    }

    public async Task<IEnumerable<LessonDto>> GetByModuleAsync(int moduleId)
    {
        var list = await _repo.GetByModuleAsync(moduleId);
        return list.Select(l => new LessonDto(l.Id, l.ModuleId, l.Title, l.Content, l.Order));
    }

    public async Task<LessonDto?> GetByIdAsync(int id)
    {
        var l = await _repo.GetByIdAsync(id);
        return l is null ? null : new LessonDto(l.Id, l.ModuleId, l.Title, l.Content, l.Order);
    }

    public async Task UpdateAsync(UpdateLessonDto dto)
    {
        var existing = await _repo.GetByIdAsync(dto.Id);
        if (existing == null) throw new KeyNotFoundException("Lesson not found");
        existing.Title = dto.Title;
        existing.Content = dto.Content;
        existing.Order = dto.Order;
        await _repo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException("Lesson not found");
        await _repo.DeleteAsync(existing);
    }
}
