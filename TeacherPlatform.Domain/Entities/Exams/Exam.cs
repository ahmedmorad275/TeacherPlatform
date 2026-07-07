using TeacherPlatform.Domain.Common;

namespace TeacherPlatform.Domain.Entities.Exams
{
    public class Exam : AuditableEntity
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public int DurationMinutes { get; set; }
        public double TotalMark { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool ShowScore { get; set; }
        public bool ShowCorrectAnswers { get; set; }
        public bool ShowMistakes { get; set; }
        public bool ShowRanking { get; set; }
        public bool IsPublished { get; set; }

        public ICollection<ExamGroup> ExamGroups { get; set; } = new List<ExamGroup>();
        public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
        public ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();

        public bool IsWithinWindow(DateTime now) => now >= StartDate && now <= EndDate;
    }
}
