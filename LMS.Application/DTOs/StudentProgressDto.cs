namespace LMS.Application.DTOs.Dashboard
{
    public class StudentProgressDto
    {
        public int UserId { get; set; }
        public string StudentName { get; set; } = "";
        public string Email { get; set; } = "";
        public int Progress { get; set; }
    }
}
