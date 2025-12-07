namespace LMS.Application.DTOs.Enrollment
{
    public class EnrolledCourseDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public int Progress { get; set; }  // 0–100
    }
}
