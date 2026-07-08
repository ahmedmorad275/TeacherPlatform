using TeacherPlatform.Application.DTOs.Scheduling;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Scheduling;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IUnitOfWork _uow;

        public ScheduleService(IUnitOfWork unitOfWork)
        {
            _uow = unitOfWork;
        }

        public async Task<int> CreateAsync(CreateScheduleDto dto)
        {
            var existing = await _uow.Schedules
                .FirstOrDefaultAsync(s => s.GroupId == dto.GroupId && s.DayOfWeek == dto.DayOfWeek);

            if (existing is not null)
                throw new BusinessRuleException("يوجد بالفعل موعد لهذه المجموعة في هذا اليوم");

            var schedule = new Schedule
            {
                GroupId = dto.GroupId,
                DayOfWeek = dto.DayOfWeek,
                StartTime = dto.StartTime,
                DurationMinutes = dto.DurationMinutes
            };

            await _uow.Schedules.AddAsync(schedule);
            await _uow.SaveChangesAsync();

            return schedule.Id;
        }

        public async Task<IReadOnlyList<ScheduleDto>> GetByGroupIdAsync(int groupId)
        {
            var schedules = await _uow.Schedules.GetByGroupWithDetailsAsync(groupId);

            return schedules.Select(s => new ScheduleDto
            {
                Id = s.Id,
                GroupId = s.GroupId,
                GroupName = s.Group.Name,
                DayOfWeek = s.DayOfWeek,
                StartTime = s.StartTime,
                DurationMinutes = s.DurationMinutes
            }).ToList();
        }

        public async Task DeleteAsync(int scheduleId)
        {
            var schedule = await _uow.Schedules.GetByIdAsync(scheduleId)
                ?? throw new NotFoundAppException("الموعد غير موجود");

            _uow.Schedules.Remove(schedule);
            await _uow.SaveChangesAsync();
        }
    }
}