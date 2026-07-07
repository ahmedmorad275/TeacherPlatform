using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Exams
{
    public class QuestionOption : BaseEntity
    {
        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
