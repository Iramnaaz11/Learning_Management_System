using LMS.Application.DTOs.LessonProgress;
using LMS.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS.Api.Controllers
{
    [ApiController]
    [Route("api/progress")]
    [Authorize(Roles = "Student")]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _progressService;

        public ProgressController(IProgressService progressService)
        {
            _progressService = progressService;
        }

        [HttpPost("complete")]
        public async Task<IActionResult> MarkComplete([FromBody] MarkLessonCompleteDto dto)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _progressService.MarkLessonCompletedAsync(userId, dto.LessonId);
            return Ok(new { message = "Lesson completed and progress updated" });
        }

        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseProgress(int courseId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _progressService.CalculateCourseProgressAsync(userId, courseId);
            return Ok(new { progress = result });
        }
    }
}
