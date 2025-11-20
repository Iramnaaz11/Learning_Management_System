namespace LMS.Domain.Entities;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    public int CreatedBy { get; set; }
    public User? Instructor { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<CourseContent>? Contents { get; set; }
    public ICollection<Enrollment>? Enrollments { get; set; }

    // IMPORTANT: Initialize Modules
    public ICollection<Module> Modules { get; set; } = new List<Module>();
}
