using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMS.Application.DTOs.Enrollment;
using LMS.Application.IServices;
using LMS.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _db;

        public EnrollmentService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task EnrollAsync(int userId, int courseId)
        {
            // course exist?
            var courseExists = await _db.Courses.AnyAsync(c => c.Id == courseId);
            if (!courseExists)
                throw new Exception("Course not found");

            // already enrolled?
            var already = await _db.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (already)
                return; // silently ignore, or throw if you prefer

            var enrollment = new Domain.Entities.Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                Progress = 0
            };

            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();
        }

        public async Task<List<EnrolledCourseDto>> GetEnrolledCoursesAsync(int userId)
        {
            return await _db.Enrollments
                .Where(e => e.UserId == userId)
                .Include(e => e.Course)
                .Select(e => new EnrolledCourseDto
                {
                    CourseId = e.CourseId,
                    Title = e.Course!.Title,
                    Description = e.Course.Description,
                    Progress = e.Progress
                })
                .ToListAsync();
        }
    }
}
