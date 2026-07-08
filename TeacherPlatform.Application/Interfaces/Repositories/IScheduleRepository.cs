using TeacherPlatform.Domain.Entities.Scheduling;

namespace TeacherPlatform.Application.Interfaces.Repositories
{
    public interface IScheduleRepository : IGenericRepository<Schedule>
    {
        Task<IReadOnlyList<Schedule>> GetByGroupWithDetailsAsync(int groupId);
    }
}