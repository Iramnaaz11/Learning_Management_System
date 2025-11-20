namespace LMS.Domain.Entities;

public class AssignmentSubmission
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public string FileUrl { get; set; } = "";
    public string? Remarks { get; set; }
    public bool IsGraded { get; set; }
    public double? Grade { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
