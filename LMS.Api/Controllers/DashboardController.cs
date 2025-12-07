using LMS.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize(Roles = "Instructor,Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // GET: api/dashboard/course/5
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetCourseDashboard(int courseId)
        {
            var data = await _dashboardService.GetCourseDashboardAsync(courseId);
            return Ok(data);
        }

        // GET: api/dashboard/students/5
        [HttpGet("students/{courseId}")]
        public async Task<IActionResult> GetStudentsProgress(int courseId)
        {
            var data = await _dashboardService.GetStudentsProgressAsync(courseId);
            return Ok(data);
        }
    }
}
