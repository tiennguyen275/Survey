namespace SurveySystem.Domain.Entities;

public class Survey : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    // Quan hệ 1 - Nhiều: Một cuộc khảo sát có nhiều câu hỏi
    // Khởi tạo sẵn List để tránh lỗi NullReferenceException
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual ICollection<Option> Options { get; set; } = new List<Option>();
    public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}