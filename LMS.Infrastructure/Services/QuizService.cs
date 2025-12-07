using LMS.Application.DTOs.Quiz;
using LMS.Application.IServices;
using LMS.Domain.Entities;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Services
{
    public class QuizService : IQuizService
    {
        private readonly ApplicationDbContext _db;

        public QuizService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<int> CreateQuizAsync(CreateQuizDto dto, int instructorId)
        {
            // Ensure lesson exists and instructor created that course
            var lesson = await _db.Lessons
                .Include(l => l.Module)
                .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

            if (lesson == null)
                throw new Exception("Lesson not found");

            var course = await _db.Courses
                .FirstOrDefaultAsync(c => c.Id == lesson.Module!.CourseId);

            if (course!.CreatedBy != instructorId)
                throw new Exception("You can only add quizzes to your own courses");

            var quiz = new Quiz
            {
                LessonId = dto.LessonId,
                Title = dto.Title,
                Questions = dto.Questions.Select(q => new Question
                {
                    Text = q.Text,
                    Options = q.Options.Select(o => new Option
                    {
                        Text = o.Text,
                        IsCorrect = o.IsCorrect
                    }).ToList()
                }).ToList()
            };

            _db.Quizzes.Add(quiz);
            await _db.SaveChangesAsync();
            return quiz.Id;
        }

        public async Task<int> SubmitQuizAsync(SubmitQuizDto dto, int studentId)
        {
            var quiz = await _db.Quizzes
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == dto.QuizId);

            if (quiz == null)
                throw new Exception("Quiz not found");

            int correct = 0;

            foreach (var answer in dto.Answers)
            {
                var question = quiz.Questions.First(q => q.Id == answer.QuestionId);
                var selected = question.Options.First(o => o.Id == answer.SelectedOptionId);

                if (selected.IsCorrect)
                    correct++;
            }

            int score = (int)((double)correct / quiz.Questions.Count * 100);

            _db.QuizAttempts.Add(new QuizAttempt
            {
                QuizId = quiz.Id,
                UserId = studentId,
                Score = score
            });

            await _db.SaveChangesAsync();
            return score;
        }
    }
}
