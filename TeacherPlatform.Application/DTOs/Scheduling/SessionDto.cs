using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Scheduling
{
    public class SessionDto
    {
        public int Id { get; set; }
        public int GroupId { get; set; }
        public string GroupName { get; set; } = default!;
        public DateOnly Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public SessionStatus Status { get; set; }
    }
}