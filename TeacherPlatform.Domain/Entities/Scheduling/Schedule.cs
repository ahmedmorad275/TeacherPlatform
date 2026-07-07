using TeacherPlatform.Domain.Common;
using TeacherPlatform.Domain.Entities.Academic;
using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Domain.Entities.Scheduling
{
    public class Schedule : BaseEntity
    {
        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public DayOfWeekEnum DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }
        public int DurationMinutes { get; set; }
    }
}
