using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Exams
{
    public class Question : AuditableEntity
    {
        public string Text { get; set; } = default!;
        public QuestionType Type { get; set; }
        public double DefaultMark { get; set; }

        public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
        public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

    }
}
