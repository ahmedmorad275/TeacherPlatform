using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Application.Interfaces.Repositories
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        Task<IReadOnlyList<Attendance>> GetBySessionIdAsync(int sessionId);
        Task<IReadOnlyList<Attendance>> GetBySessionWithStudentDetailsAsync(int sessionId);
        Task<IReadOnlyList<Attendance>> GetStudentHistoryAsync(int studentId);
    }
}