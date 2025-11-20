namespace LMS.Domain.Entities;

public class Module
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public string Title { get; set; } = "";
    public string? Description { get; set; }

    public int Order { get; set; }

    // Initialize Lessons to avoid null reference & EF warnings
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
