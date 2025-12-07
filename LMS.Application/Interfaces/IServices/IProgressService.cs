using System.Threading.Tasks;

namespace LMS.Application.IServices
{
    public interface IProgressService
    {
        Task MarkLessonCompletedAsync(int userId, int lessonId);
        Task<int> CalculateCourseProgressAsync(int userId, int courseId);
    }
}
