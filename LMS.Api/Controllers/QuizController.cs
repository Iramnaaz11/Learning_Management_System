using LMS.Application.DTOs.Quiz;
using LMS.Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LMS.Api.Controllers
{
    [ApiController]
    [Route("api/quiz")]
    public class QuizController : ControllerBase
    {
        private readonly IQuizService _quizService;

        public QuizController(IQuizService quizService)
        {
            _quizService = quizService;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Instructor")]
        public async Task<IActionResult> CreateQuiz(CreateQuizDto dto)
        {
            int instructorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            int quizId = await _quizService.CreateQuizAsync(dto, instructorId);
            return Ok(new { quizId });
        }

        [HttpPost("submit")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> SubmitQuiz(SubmitQuizDto dto)
        {
            int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            int score = await _quizService.SubmitQuizAsync(dto, studentId);
            return Ok(new { score });
        }
    }
}
