namespace LMS.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public int CourseId { get; set; }

    public int Progress { get; set; } = 0; // 0–100

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Course? Course { get; set; }
}
