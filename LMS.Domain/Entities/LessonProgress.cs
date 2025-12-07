namespace LMS.Domain.Entities
{
    public class LessonProgress
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public int UserId { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        public Lesson? Lesson { get; set; }
        public User? User { get; set; }
    }
}
