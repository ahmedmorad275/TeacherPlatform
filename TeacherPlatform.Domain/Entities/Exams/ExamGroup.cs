using TeacherPlatform.Domain.Entities.Academic;

namespace TeacherPlatform.Domain.Entities.Exams
{
    public class ExamGroup
    {
        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;
    }
}
