using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Application.Interfaces.Repositories
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IReadOnlyList<Session>> GetByGroupAndDateRangeAsync(int groupId, DateOnly from, DateOnly to);
    }
}