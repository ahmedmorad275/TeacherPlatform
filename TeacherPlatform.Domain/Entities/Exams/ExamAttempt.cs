using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Identity;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Exams
{
    public class ExamAttempt : BaseEntity
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? SubmitTime { get; set; }
        public double? Score { get; set; }
        public ExamAttemptStatus Status { get; set; } = ExamAttemptStatus.InProgress;

        public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();

    }
}
