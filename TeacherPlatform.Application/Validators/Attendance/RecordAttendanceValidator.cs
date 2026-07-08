using FluentValidation;
using TeacherPlatform.Application.DTOs.Attendance;

namespace TeacherPlatform.Application.Validators.Attendance
{
    public class RecordAttendanceValidator : AbstractValidator<RecordAttendanceDto>
    {
        public RecordAttendanceValidator()
        {
            RuleFor(x => x.SessionId).GreaterThan(0);
            RuleFor(x => x.Entries).NotEmpty().WithMessage("يجب إدخال بيانات حضور طالب واحد على الأقل");

            RuleForEach(x => x.Entries).ChildRules(entry =>
            {
                entry.RuleFor(e => e.StudentId).GreaterThan(0);
            });
        }
    }
}