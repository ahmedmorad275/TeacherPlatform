using TeacherPlatform.Domain.Enums;

namespace TeacherPlatform.Application.DTOs.Attendance
{
    public class RecordAttendanceDto
    {
        public int SessionId { get; set; }
        public List<StudentAttendanceEntryDto> Entries { get; set; } = new();
    }

    public class StudentAttendanceEntryDto
    {
        public int StudentId { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}