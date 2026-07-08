using Microsoft.EntityFrameworkCore;
using TeacherPlatform.Application.Interfaces.Repositories;
using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Infrastructure.Persistence.Repositories
{
    public class ScheduleRepository : GenericRepository<Schedule>, IScheduleRepository
    {
        public ScheduleRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Schedule>> GetByGroupWithDetailsAsync(int groupId)
            => await _context.Schedules
                .Include(s => s.Group)
                .Where(s => s.GroupId == groupId)
                .ToListAsync();
    }
}