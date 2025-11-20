using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/modules/{moduleId}/[controller]")]
public class LessonController : ControllerBase
{
    private readonly ILessonService _svc;
    public LessonController(ILessonService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetByModule(int moduleId) => Ok(await _svc.GetByModuleAsync(moduleId));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int moduleId, int id)
    {
        var l = await _svc.GetByIdAsync(id);
        if (l == null || l.ModuleId != moduleId) return NotFound();
        return Ok(l);
    }

    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(int moduleId, [FromBody] CreateLessonDto dto)
    {
        if (moduleId != dto.ModuleId) return BadRequest();
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { moduleId = created.ModuleId, id = created.Id }, created);
    }

    [Authorize(Roles = "Instructor,Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int moduleId, int id, [FromBody] UpdateLessonDto dto)
    {
        if (id != dto.Id) return BadRequest();
        await _svc.UpdateAsync(dto);
        return NoContent();
    }

    [Authorize(Roles = "Instructor,Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int moduleId, int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}
