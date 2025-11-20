namespace LMS.Domain.Entities;

public class Lesson
{
    public int Id { get; set; }

    public int ModuleId { get; set; }
    public Module? Module { get; set; }

    public string Title { get; set; } = "";
    public string? Content { get; set; }

    public int Order { get; set; }

    // Initialize to avoid null reference issues
    public ICollection<LessonContent> Contents { get; set; } = new List<LessonContent>();
}
