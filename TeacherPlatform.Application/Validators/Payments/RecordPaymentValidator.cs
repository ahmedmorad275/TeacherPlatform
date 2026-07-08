using FluentValidation;
using TeacherPlatform.Application.DTOs.Payments;

namespace TeacherPlatform.Application.Validators.Payments
{
    public class RecordPaymentValidator : AbstractValidator<RecordPaymentDto>
    {
        public RecordPaymentValidator()
        {
            RuleFor(x => x.StudentId).GreaterThan(0);
            RuleFor(x => x.Month).InclusiveBetween(1, 12);
            RuleFor(x => x.Year).InclusiveBetween(2026, 2100);
            RuleFor(x => x.Amount).GreaterThan(0);
        }
    }
}