using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using LMS.Domain.Entities;
using LMS.Infrastructure.Repositories;

namespace LMS.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _repo;
    public CourseService(ICourseRepository repo) => _repo = repo;

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        var entity = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            CreatedBy = dto.CreatedBy
        };
        var created = await _repo.AddAsync(entity);
        return new CourseDto(created.Id, created.Title, created.Description, created.CreatedBy, created.CreatedAt);
    }

    public async Task<IEnumerable<CourseDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return list.Select(c => new CourseDto(c.Id, c.Title, c.Description, c.CreatedBy, c.CreatedAt));
    }

    public async Task<CourseDto?> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdAsync(id);
        return c is null ? null : new CourseDto(c.Id, c.Title, c.Description, c.CreatedBy, c.CreatedAt);
    }

    public async Task UpdateAsync(UpdateCourseDto dto)
    {
        var existing = await _repo.GetByIdAsync(dto.Id);
        if (existing == null) throw new KeyNotFoundException("Course not found");
        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException("Course not found");
        await _repo.DeleteAsync(existing);
    }
}
