using LMS.Application.DTOs.Dashboard;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LMS.Application.IServices
{
    public interface IDashboardService
    {
        Task<CourseDashboardDto> GetCourseDashboardAsync(int courseId);
        Task<List<StudentProgressDto>> GetStudentsProgressAsync(int courseId);
    }
}
