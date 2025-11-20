namespace LMS.Domain.Entities;

public class CourseContent
{
    public int Id { get; set; }
    public int CourseId { get; set; }

    public string Title { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string ContentType { get; set; } = "";  // pdf, video

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Course? Course { get; set; }
}
