using LMS.Application.IServices;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Services
{
    public class ProgressService : IProgressService
    {
        private readonly ApplicationDbContext _db;

        public ProgressService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task MarkLessonCompletedAsync(int userId, int lessonId)
        {
            var lesson = await _db.Lessons
                                  .Include(l => l.Module)
                                  .FirstOrDefaultAsync(l => l.Id == lessonId);

            if (lesson == null)
                throw new Exception("Lesson not found");

            // Already completed?
            var existing = await _db.LessonProgresses
                .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == lessonId);

            if (existing != null)
                return;

            // Add completion record
            _db.LessonProgresses.Add(new Domain.Entities.LessonProgress
            {
                LessonId = lessonId,
                UserId = userId,
                IsCompleted = true,
                CompletedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            // Recalculate course progress
            await CalculateCourseProgressAsync(userId, lesson.Module!.CourseId);
        }

        public async Task<int> CalculateCourseProgressAsync(int userId, int courseId)
        {
            var totalLessons = await _db.Lessons
                .Where(l => l.Module!.CourseId == courseId)
                .CountAsync();

            if (totalLessons == 0)
                return 0;

            var completedLessons = await _db.LessonProgresses
                .Include(lp => lp.Lesson)
                .Where(lp => lp.UserId == userId && lp.Lesson!.Module!.CourseId == courseId)
                .CountAsync();

            int progress = (int)((double)completedLessons / totalLessons * 100);

            // Update enrollment table
            var enrollment = await _db.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment != null)
            {
                enrollment.Progress = progress;
                await _db.SaveChangesAsync();
            }

            return progress;
        }
    }
}
