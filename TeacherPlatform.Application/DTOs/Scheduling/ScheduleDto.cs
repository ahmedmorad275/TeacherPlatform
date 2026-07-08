using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Scheduling
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; } = default!;
        public DayOfWeekEnum DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationMinutes { get; set; }
    }
}