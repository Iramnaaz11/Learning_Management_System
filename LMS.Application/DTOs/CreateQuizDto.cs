namespace LMS.Application.DTOs.Quiz
{
    public class CreateQuizDto
    {
        public int LessonId { get; set; }
        public string Title { get; set; } = "";
        public List<CreateQuestionDto> Questions { get; set; } = new();
    }

    public class CreateQuestionDto
    {
        public string Text { get; set; } = "";
        public List<CreateOptionDto> Options { get; set; } = new();
    }

    public class CreateOptionDto
    {
        public string Text { get; set; } = "";
        public bool IsCorrect { get; set; }
    }
}
