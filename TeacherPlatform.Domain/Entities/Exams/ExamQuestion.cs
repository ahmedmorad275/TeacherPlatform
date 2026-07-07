namespace TeacherPlatform.Domain.Entities.Exams
{
    public class ExamQuestion
    {
        public int ExamId { get; set; }
        public Exam Exam { get; set; } = default!;

        public int QuestionId { get; set; }
        public Question Question { get; set; } = default!;

        public int Order { get; set; }
        public double? MarkOverride { get; set; }

    }
}
