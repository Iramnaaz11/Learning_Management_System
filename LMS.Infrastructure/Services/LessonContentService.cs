using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Services;

public class LessonContentService : ILessonContentService
{
    private readonly ApplicationDbContext _context;

    public LessonContentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LessonContentDto> CreateAsync(CreateLessonContentDto dto, FileUploadDto? file = null)
    {
        string fileUrl = "";

        if (file != null)
        {
            // Save file manually inside Infrastructure folder
            string uploadPath = Path.Combine("Uploads", "LessonContents");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            string fileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            string fullPath = Path.Combine(uploadPath, fileName);

            await File.WriteAllBytesAsync(fullPath, file.Data);

            fileUrl = fullPath.Replace("\\", "/");
        }

        var content = new LessonContent
        {
            LessonId = dto.LessonId,
            Title = dto.Title,
            FileUrl = fileUrl,
            ContentType = dto.ContentType
        };

        _context.LessonContents.Add(content);
        await _context.SaveChangesAsync();

        return new LessonContentDto
        {
            Id = content.Id,
            LessonId = content.LessonId,
            Title = content.Title,
            FileUrl = content.FileUrl,
            ContentType = content.ContentType
        };
    }

    public async Task<IEnumerable<LessonContentDto>> GetByLessonAsync(int lessonId)
    {
        return await _context.LessonContents
            .Where(x => x.LessonId == lessonId)
            .Select(x => new LessonContentDto
            {
                Id = x.Id,
                LessonId = x.LessonId,
                Title = x.Title,
                FileUrl = x.FileUrl,
                ContentType = x.ContentType
            })
            .ToListAsync();
    }

    public async Task<LessonContentDto?> GetByIdAsync(int id)
    {
        var x = await _context.LessonContents.FindAsync(id);
        if (x == null) return null;

        return new LessonContentDto
        {
            Id = x.Id,
            LessonId = x.LessonId,
            Title = x.Title,
            FileUrl = x.FileUrl,
            ContentType = x.ContentType
        };
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.LessonContents.FindAsync(id);
        if (entity == null) return;

        _context.LessonContents.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
