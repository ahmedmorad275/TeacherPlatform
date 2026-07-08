using FluentValidation;
using TeacherPlatform.Application.DTOs.Scheduling;

namespace TeacherPlatform.Application.Validators.Scheduling
{
    public class CreateScheduleValidator : AbstractValidator<CreateScheduleDto>
    {
        public CreateScheduleValidator()
        {
            RuleFor(x => x.GroupId).GreaterThan(0);
            RuleFor(x => x.DurationMinutes).InclusiveBetween(15, 240)
                .WithMessage("مدة الحصة يجب أن تكون بين 15 و240 دقيقة");
        }
    }
}