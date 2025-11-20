namespace LMS.Application.DTOs;

public class CreateLessonContentDto
{
    public int LessonId { get; set; }
    public string Title { get; set; } = "";
    public string? ContentType { get; set; }
}
