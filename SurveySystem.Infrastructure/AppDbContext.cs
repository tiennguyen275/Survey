using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Entities; // Tham chiếu đến Domain
using SurveySystem.Domain.Enums; // Tham chiếu đến Enums nếu cần thiết

namespace SurveySystem.Infrastructure.Data;

public class AppDbContext : DbContext
{
    // 1. Constructor: Để nhận cấu hình (chuỗi kết nối) từ bên ngoài
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // 2. Khai báo các bảng (DbSet)
    public DbSet<Survey> Surveys { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<Submission> Submissions { get; set; }
    public DbSet<Answer> Answers { get; set; }

    // 3. Cấu hình chi tiết bàng Fluent API
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var surveyId = Guid.NewGuid();
        modelBuilder.Entity<Survey>().HasData(new Survey
        {
            Id = surveyId,
            Title = "Khảo sát về thói quen sử dụng điện thoại",
            Description = "Chúng tôi muốn tìm hiểu về thói quen sử dụng điện thoại của bạn.",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });

        var questionId = Guid.NewGuid();
        modelBuilder.Entity<Question>().HasData(new Question
        {
            Id = questionId,
            SurveyId = surveyId,
            Content = "Bạn sử dụng điện thoại bao nhiêu giờ mỗi ngày?",
            Type = QuestionType.MultipleChoice,
            CreatedAt = DateTime.UtcNow
        });

        modelBuilder.Entity<Option>().HasData(
            new Option
            {
                Id = Guid.NewGuid(),
                QuestionId = questionId,
                Text = "Dưới 1 giờ",
                CreatedAt = DateTime.UtcNow
            },
            new Option
            {
                Id = Guid.NewGuid(),
                QuestionId = questionId,
                Text = "1-3 giờ",
                CreatedAt = DateTime.UtcNow
            },
            new Option
            {
                Id = Guid.NewGuid(),
                QuestionId = questionId,
                Text = "Trên 3 giờ",
                CreatedAt = DateTime.UtcNow
            }
        );

        // Cấu hình Survey
        modelBuilder.Entity<Survey>(entity =>
        {
            entity.Property(s => s.Title).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Answer>(entity =>
        {
            // Quan hệ với Question: Chuyển sang NoAction hoặc Restrict để tránh lỗi khi xóa Question
            entity.HasOne(a => a.Question)
                .WithMany(q => q.Answers)
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Restrict); // Hoặc DeleteBehavior.NoAction

            // Quan hệ với Submission: Chuyển sang NoAction hoặc Restrict để tránh lỗi khi xóa Submission
            entity.HasOne(a => a.Submission)
                .WithMany(s => s.Answers)
                .HasForeignKey(a => a.SubmissionId)
                .OnDelete(DeleteBehavior.Restrict); // Hoặc DeleteBehavior.NoAction
        });


        // Cấu hình quan hệ với Question
        modelBuilder.Entity<Option>()
            .HasOne(o => o.Question)
            .WithMany(q => q.Options) // Đảm bảo Question.cs đã có property Options
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
