using TeacherPlatform.Application.DTOs.Scheduling;

namespace TeacherPlatform.Application.Interfaces.Services
{
    public interface ISessionService
    {
        Task GenerateSessionsForTomorrowAsync();
        Task<int> CreateManualSessionAsync(CreateManualSessionDto dto);
        Task<IReadOnlyList<SessionDto>> GetByGroupAndDateRangeAsync(int groupId, DateOnly from, DateOnly to);
        Task CancelSessionAsync(int sessionId);
    }
}