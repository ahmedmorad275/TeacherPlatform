using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Attendance
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = default!;
        public AttendanceStatus Status { get; set; }
        public DateTime RecordedAt { get; set; }
    }
}