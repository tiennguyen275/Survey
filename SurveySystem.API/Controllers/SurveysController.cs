using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SurveySystem.Infrastructure.Data;
using SurveySystem.Domain.Entities;

namespace SurveySystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveysController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Contructor Injection để nhận AppDbContext từ hệ thống DI đã đăng ký trong Program.cs 
        public SurveysController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/survey - Lấy tất cả các cuộc khảo sát
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Survey>>> GetSurveys()
        {
            var surveys = await _context.Surveys
                .Include(s => s.Questions) // Bao gồm câu hỏi liên quan
                .ThenInclude(q => q.Options) // Bao gồm các lựa chọn của câu hỏi
                .ToListAsync();
            return Ok(surveys);
        }

        // GET: api/survey/{id} - Lấy chi tiết 1 cuộc khảo sát thèm theo các câu hỏi
        [HttpGet("{id}")]
        public async Task<ActionResult<Survey>> GetSurvey(Guid id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions) // Bao gồm câu hỏi liên quan
                .ThenInclude(q => q.Options) // Bao gồm các lựa chọn của câu hỏi
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();

            return Ok(survey);
        }

        [HttpPost("submit")]
        public async Task<ActionResult> SubmitSurvey([FromBody] SubmissionsRequest request)
        {
            var submission = new Submission
            {
                Id = Guid.NewGuid(),
                SurveyId = request.SurveyId,
                CreatedAt = DateTime.UtcNow,
                UserId = Guid.Empty
            };

            // 2. Duyệt qua từng câu trả lời trong yêu cầu để biến nó thành thực thể Answer
            foreach (var ans in request.Answers)
            {
                var answerEntity = new Answer
                {
                    Id = Guid.NewGuid(),
                    SubmissionId = submission.Id, // Nối với phong bì tạo ở trên
                    QuestionId = ans.QuestionId,
                    OptionId = ans.OptionId,
                    TextAnswer = ans.TextAnswer,
                    CreatedAt = DateTime.UtcNow
                };

                // Thêm vào danh sách Answer của Submission
                submission.Answers.Add(answerEntity);
            }

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();

            return Ok(new {Message = "Nộp bài thành công!", SubmissionId = submission.Id});
        }
    }
}