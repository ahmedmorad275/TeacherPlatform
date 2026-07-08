using FluentValidation;
using TeacherPlatform.Application.DTOs.Payments;

namespace TeacherPlatform.Application.Validators.Payments
{
    public class GenerateMonthlyDuesValidator : AbstractValidator<GenerateMonthlyDuesDto>
    {
        public GenerateMonthlyDuesValidator()
        {
            RuleFor(x => x.Month).InclusiveBetween(1, 12);
            RuleFor(x => x.Year).InclusiveBetween(2026, 2100);
            RuleFor(x => x.Amount).GreaterThan(0);
        }
    }
}