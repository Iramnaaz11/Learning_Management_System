using LMS.Domain.Entities;

public class Quiz
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    public int LessonId { get; set; }
    public string Title { get; set; } = "";
    public int PassingPercentage { get; set; } = 70;

    public ICollection<Question>? Questions { get; set; }
    public ICollection<QuizAttempt>? Attempts { get; set; }

    public Lesson? Lesson { get; set; }
}
