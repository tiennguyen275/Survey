using SurveySystem.Domain.Entities;
public class Option : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public Guid QuestionId { get; set; }
    public int Order { get; set; }
    public virtual Question Question { get; set; } = null!;
}