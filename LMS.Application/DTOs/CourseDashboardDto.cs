namespace LMS.Application.DTOs.Dashboard
{
    public class CourseDashboardDto
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = "";
        public int TotalLessons { get; set; }
        public int TotalStudents { get; set; }
        public double AverageProgress { get; set; }
    }
}
