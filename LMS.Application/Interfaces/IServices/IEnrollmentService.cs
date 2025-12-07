using LMS.Application.DTOs.Enrollment;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LMS.Application.IServices
{
    public interface IEnrollmentService
    {
        Task EnrollAsync(int userId, int courseId);
        Task<List<EnrolledCourseDto>> GetEnrolledCoursesAsync(int userId);
    }
}

