using TeacherPlatform.Application.DTOs.Scheduling;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface IScheduleService
    {
        Task<int> CreateAsync(CreateScheduleDto dto);
        Task<IReadOnlyList<ScheduleDto>> GetByGroupIdAsync(int groupId);
        Task DeleteAsync(int scheduleId);
    }
}