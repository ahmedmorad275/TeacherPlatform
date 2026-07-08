using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Session>> GetByGroupAndDateRangeAsync(int groupId, DateOnly from, DateOnly to)
            => await _context.Sessions
                .Include(s => s.Group)
                .Where(s => s.GroupId == groupId && s.Date >= from && s.Date <= to)
                .OrderBy(s => s.Date)
                .ToListAsync();
    }
}