using SurveySystem.Domain.Enums;

namespace SurveySystem.Domain.Entities;

public class Question : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    // Use enum to represent the type of question (e.g., Multiple Choice, Text, Rating) no need to store as string in database, we can use int and map to enum
    public QuestionType Type { get; set; }
    public int Order { get; set; }
    public Guid SurveyId { get; set; }
    public virtual Survey Survey { get; set; } = null!;
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
    public virtual ICollection<Option> Options { get; set; } = new List<Option>();
}