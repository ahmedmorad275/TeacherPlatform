using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Scheduling
{
    public class Session : BaseEntity
    {
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public int? ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        public DateOnly Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

        public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    }
}
