public class SubmissionsRequest
{
    public Guid SurveyId { get; set; }
    public List<AnswerRequest> Answers { get; set; } = new List<AnswerRequest>();
}

public class AnswerRequest
{
    public Guid QuestionId { get; set; }
    public Guid? OptionId { get; set; } // Nếu là trắc nghiệm
    public string? TextAnswer { get; set; } // Nếu là tự luận
    
}