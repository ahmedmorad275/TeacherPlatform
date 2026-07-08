using TeacherPlatform.Application.DTOs.Attendance;
using TeacherPlatform.Application.Interfaces.Persistence;
using TeacherPlatform.Application.Interfaces.Services;
using TeacherPlatform.Domain.Entities.Scheduling;
using TeacherPlatform.Domain.Exceptions;

namespace TeacherPlatform.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IUnitOfWork _uow;

        public AttendanceService(IUnitOfWork unitOfWork)
        {
            _uow = unitOfWork;
        }

        public async Task RecordAsync(RecordAttendanceDto dto, int recordedByUserId)
        {
            var session = await _uow.Sessions.GetByIdAsync(dto.SessionId)
                ?? throw new NotFoundAppException("الحصة غير موجودة");

            var existingAttendances = await _uow.Attendances.GetBySessionIdAsync(dto.SessionId);
            var existingByStudentId = existingAttendances.ToDictionary(a => a.StudentId);

            foreach (var entry in dto.Entries)
            {
                if (existingByStudentId.TryGetValue(entry.StudentId, out var existing))
                {
                    existing.Status = entry.Status;
                    existing.RecordedByUserId = recordedByUserId;
                    existing.RecordedAt = DateTime.UtcNow;
                }
                else
                {
                    var attendance = new Attendance
                    {
                        SessionId = dto.SessionId,
                        StudentId = entry.StudentId,
                        Status = entry.Status,
                        RecordedByUserId = recordedByUserId,
                        RecordedAt = DateTime.UtcNow
                    };

                    await _uow.Attendances.AddAsync(attendance);
                }
            }

            await _uow.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<AttendanceDto>> GetBySessionAsync(int sessionId)
        {
            var attendances = await _uow.Attendances.GetBySessionWithStudentDetailsAsync(sessionId);

            return attendances.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentId = a.StudentId,
                StudentName = a.Student.FullName,
                Status = a.Status,
                RecordedAt = a.RecordedAt
            }).ToList();
        }

        public async Task<IReadOnlyList<StudentAttendanceHistoryDto>> GetStudentHistoryAsync(int studentId)
        {
            var attendances = await _uow.Attendances.GetStudentHistoryAsync(studentId);

            return attendances.Select(a => new StudentAttendanceHistoryDto
            {
                SessionDate = a.Session.Date,
                Status = a.Status
            }).ToList();
        }
    }
}