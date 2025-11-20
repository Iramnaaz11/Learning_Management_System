namespace LMS.Domain.Entities;

public class LessonContent
{
    public int Id { get; set; }

    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    public string Title { get; set; } = "";
    public string FileUrl { get; set; } = "";
    public string ContentType { get; set; } = ""; // video, pdf, image
}
