using System.Security.Claims;
using System.Threading.Tasks;
using LMS.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Student")]   // students only by default
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // POST: api/enrollment/{courseId}
        [HttpPost("{courseId:int}")]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = GetUserId();
            await _enrollmentService.EnrollAsync(userId, courseId);
            return Ok(new { message = "Enrolled successfully" });
        }

        // GET: api/enrollment/my-courses
        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            var userId = GetUserId();
            var courses = await _enrollmentService.GetEnrolledCoursesAsync(userId);
            return Ok(courses);
        }

        private int GetUserId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(idClaim))
                throw new Exception("User id not found in token");

            return int.Parse(idClaim);
        }
    }
}
