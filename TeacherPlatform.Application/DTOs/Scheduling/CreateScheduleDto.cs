using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Scheduling
{
    public class CreateScheduleDto
    {
        public int GroupId { get; set; }
        public DayOfWeekEnum DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationMinutes { get; set; }
    }
}