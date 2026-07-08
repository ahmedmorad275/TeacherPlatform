using TeacherPlatform.Application.DTOs.Scheduling;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Scheduling;
using TeacherPlatform.Domain.Enums;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _uow;

        public SessionService(IUnitOfWork unitOfWork)
        {
            _uow = unitOfWork;
        }

        public async Task GenerateSessionsForTomorrowAsync()
        {
            var tomorrow = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
            var tomorrowDayOfWeek = MapToDayOfWeekEnum(tomorrow.DayOfWeek);

            var schedulesForTomorrow = await _uow.Schedules
                .FindAsync(s => s.DayOfWeek == tomorrowDayOfWeek);

            foreach (var schedule in schedulesForTomorrow)
            {
                // منع تكرار توليد نفس الـ Session لو الـ Job اتنفذ مرتين بالغلط
                var alreadyExists = await _uow.Sessions
                    .FirstOrDefaultAsync(s => s.GroupId == schedule.GroupId && s.Date == tomorrow);

                if (alreadyExists is not null)
                    continue;

                var session = new Session
                {
                    GroupId = schedule.GroupId,
                    ScheduleId = schedule.Id,
                    Date = tomorrow,
                    StartTime = schedule.StartTime,
                    Status = SessionStatus.Scheduled
                };

                await _uow.Sessions.AddAsync(session);
            }

            await _uow.SaveChangesAsync();
        }

        public async Task<int> CreateManualSessionAsync(CreateManualSessionDto dto)
        {
            var existing = await _uow.Sessions
                .FirstOrDefaultAsync(s => s.GroupId == dto.GroupId && s.Date == dto.Date);

            if (existing is not null)
                throw new BusinessRuleException("يوجد بالفعل حصة لهذه المجموعة في هذا التاريخ");

            var session = new Session
            {
                GroupId = dto.GroupId,
                ScheduleId = null,
                Date = dto.Date,
                StartTime = dto.StartTime,
                Status = SessionStatus.Scheduled
            };

            await _uow.Sessions.AddAsync(session);
            await _uow.SaveChangesAsync();

            return session.Id;
        }

        public async Task<IReadOnlyList<SessionDto>> GetByGroupAndDateRangeAsync(int groupId, DateOnly from, DateOnly to)
        {
            var sessions = await _uow.Sessions.GetByGroupAndDateRangeAsync(groupId, from, to);

            return sessions.Select(s => new SessionDto
            {
                Id = s.Id,
                GroupId = s.GroupId,
                GroupName = s.Group.Name,
                Date = s.Date,
                StartTime = s.StartTime,
                Status = s.Status
            }).ToList();
        }

        public async Task CancelSessionAsync(int sessionId)
        {
            var session = await _uow.Sessions.GetByIdAsync(sessionId)
                ?? throw new NotFoundAppException("الحصة غير موجودة");

            session.Status = SessionStatus.Cancelled;
            await _uow.SaveChangesAsync();
        }

        private static DayOfWeekEnum MapToDayOfWeekEnum(DayOfWeek systemDay) => systemDay switch
        {
            DayOfWeek.Saturday => DayOfWeekEnum.Saturday,
            DayOfWeek.Sunday => DayOfWeekEnum.Sunday,
            DayOfWeek.Monday => DayOfWeekEnum.Monday,
            DayOfWeek.Tuesday => DayOfWeekEnum.Tuesday,
            DayOfWeek.Wednesday => DayOfWeekEnum.Wednesday,
            DayOfWeek.Thursday => DayOfWeekEnum.Thursday,
            DayOfWeek.Friday => DayOfWeekEnum.Friday,
            _ => throw new ArgumentOutOfRangeException(nameof(systemDay))
        };
    }
}