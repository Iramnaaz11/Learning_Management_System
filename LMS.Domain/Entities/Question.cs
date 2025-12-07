namespace LMS.Domain.Entities;

public class Question
{
    public int Id { get; set; }

    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }

    public string Text { get; set; } = "";
    public bool IsMultipleChoice { get; set; } = true;

    public List<Option> Options { get; set; } = new();

    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
