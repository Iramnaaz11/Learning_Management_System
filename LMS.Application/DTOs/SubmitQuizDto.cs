namespace LMS.Application.DTOs.Quiz
{
    public class SubmitQuizDto
    {
        public int QuizId { get; set; }
        public List<SubmitAnswerDto> Answers { get; set; } = new();
    }

    public class SubmitAnswerDto
    {
        public int QuestionId { get; set; }
        public int SelectedOptionId { get; set; }
    }
}
