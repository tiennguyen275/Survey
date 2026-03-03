using SurveySystem.Domain.Entities;

public class Answer : BaseEntity
{
    public Guid QuestionId { get; set; }
    public Guid SubmissionId { get; set; }
    public string? TextAnswer { get; set; } // Dùng cho câu hỏi dạng text
    public Guid? OptionId { get; set; } // Dùng cho câu hỏi dạng multiple choice
    public virtual Question Question { get; set; } = null!;
    public virtual Submission Submission { get; set; } = null!;

}