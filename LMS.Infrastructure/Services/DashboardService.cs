using LMS.Application.DTOs.Dashboard;
using LMS.Application.IServices;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _db;

        public DashboardService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<CourseDashboardDto> GetCourseDashboardAsync(int courseId)
        {
            var course = await _db.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
                throw new Exception("Course not found");

            int totalLessons = await _db.Lessons
                .Where(l => l.Module!.CourseId == courseId)
                .CountAsync();

            int totalStudents = await _db.Enrollments
                .Where(e => e.CourseId == courseId)
                .CountAsync();

            double avgProgress = await _db.Enrollments
                .Where(e => e.CourseId == courseId)
                .AverageAsync(e => (double)e.Progress);

            return new CourseDashboardDto
            {
                CourseId = course.Id,
                CourseTitle = course.Title,
                TotalLessons = totalLessons,
                TotalStudents = totalStudents,
                AverageProgress = Math.Round(avgProgress, 2)
            };
        }

        public async Task<List<StudentProgressDto>> GetStudentsProgressAsync(int courseId)
        {
            return await _db.Enrollments
                .Include(e => e.User)
                .Where(e => e.CourseId == courseId)
                .Select(e => new StudentProgressDto
                {
                    UserId = e.UserId,
                    StudentName = e.User!.FullName,
                    Email = e.User.Email,
                    Progress = e.Progress
                })
                .ToListAsync();
        }
    }
}
