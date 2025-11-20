namespace LMS.Application.DTOs;

public class LessonContentDto
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string ContentType { get; set; } = "";
}
