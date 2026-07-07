using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Exams
{
    public class StudentAnswer : BaseEntity
    {
        public int ExamAttemptId { get; set; }
        public ExamAttempt ExamAttempt { get; set; } = null!;

        public int QuestionId { get; set; }
        public Question Question { get; set; } = null!;

        public int? SelectedOptionId { get; set; }
        public QuestionOption? SelectedOption { get; set; }

        public bool? IsCorrect { get; set; }
    }
}
