using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Attendance
{
    public class StudentAttendanceHistoryDto
    {
        public DateOnly SessionDate { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}