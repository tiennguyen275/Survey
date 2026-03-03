public class Submission : BaseEntity
{
    public Guid SurveyId { get; set; }
    public Guid UserId { get; set; }
    public DateTime SubmittedAt { get; set; }

    // Quan hệ 1 - Nhiều: Một submission có nhiều câu trả lời
    public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
}