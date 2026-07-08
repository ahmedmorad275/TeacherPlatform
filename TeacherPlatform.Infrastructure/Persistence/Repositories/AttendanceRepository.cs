using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Attendance>> GetBySessionIdAsync(int sessionId)
            => await _context.Attendances.Where(a => a.SessionId == sessionId).ToListAsync();

        public async Task<IReadOnlyList<Attendance>> GetBySessionWithStudentDetailsAsync(int sessionId)
            => await _context.Attendances
                .Include(a => a.Student)
                .Where(a => a.SessionId == sessionId)
                .ToListAsync();

        public async Task<IReadOnlyList<Attendance>> GetStudentHistoryAsync(int studentId)
            => await _context.Attendances
                .Include(a => a.Session)
                .Where(a => a.StudentId == studentId)
                .OrderByDescending(a => a.Session.Date)
                .ToListAsync();
    }
}