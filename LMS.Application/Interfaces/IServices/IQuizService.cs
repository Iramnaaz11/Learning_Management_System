using LMS.Application.DTOs.Quiz;
using System.Threading.Tasks;

namespace LMS.Application.IServices
{
    public interface IQuizService
    {
        Task<int> CreateQuizAsync(CreateQuizDto dto, int instructorId);
        Task<int> SubmitQuizAsync(SubmitQuizDto dto, int studentId);
    }
}
