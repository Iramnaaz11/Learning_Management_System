using LMS.Application.DTOs;
using LMS.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api/courses/{courseId}/[controller]")]
public class ModuleController : ControllerBase
{
    private readonly IModuleService _svc;
    public ModuleController(IModuleService svc) => _svc = svc;

    [HttpGet]
    public async Task<IActionResult> GetByCourse(int courseId) => Ok(await _svc.GetByCourseAsync(courseId));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int courseId, int id)
    {
        var m = await _svc.GetByIdAsync(id);
        if (m == null || m.CourseId != courseId) return NotFound();
        return Ok(m);
    }

    [Authorize(Roles = "Instructor,Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(int courseId, [FromBody] CreateModuleDto dto)
    {
        if (courseId != dto.CourseId) return BadRequest();
        var created = await _svc.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { courseId = created.CourseId, id = created.Id }, created);
    }

    [Authorize(Roles = "Instructor,Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int courseId, int id, [FromBody] UpdateModuleDto dto)
    {
        if (id != dto.Id) return BadRequest();
        await _svc.UpdateAsync(dto);
        return NoContent();
    }

    [Authorize(Roles = "Instructor,Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int courseId, int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}
