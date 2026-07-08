using TeacherPlatform.Application.DTOs.Attendance;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface IAttendanceService
    {
        Task RecordAsync(RecordAttendanceDto dto, int recordedByUserId);
        Task<IReadOnlyList<AttendanceDto>> GetBySessionAsync(int sessionId);
        Task<IReadOnlyList<StudentAttendanceHistoryDto>> GetStudentHistoryAsync(int studentId);
    }
}