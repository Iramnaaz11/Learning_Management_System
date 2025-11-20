using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/lesson-content")]
public class LessonContentController : ControllerBase
{
    private readonly ILessonContentService _service;

    public LessonContentController(ILessonContentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromForm] int lessonId,
        [FromForm] string title,
        [FromForm] string? contentType,
        [FromForm] IFormFile? file)
    {
        var dto = new CreateLessonContentDto
        {
            LessonId = lessonId,
            Title = title,
            ContentType = contentType
        };

        FileUploadDto? upload = null;

        if (file != null)
        {
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);

            upload = new FileUploadDto
            {
                FileName = file.FileName,
                Data = ms.ToArray()
            };
        }

        var result = await _service.CreateAsync(dto, upload);
        return Ok(result);
    }

    [HttpGet("lesson/{lessonId}")]
    public async Task<IActionResult> GetByLesson(int lessonId)
        => Ok(await _service.GetByLessonAsync(lessonId));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var x = await _service.GetByIdAsync(id);
        if (x == null) return NotFound();
        return Ok(x);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
