using FluentValidation;
using TeacherPlatform.Application.DTOs.Students;

namespace TeacherPlatform.Application.Validators.Students
{
    public class ReviewRegistrationRequestValidator : AbstractValidator<ReviewRegistrationRequestDto>
    {
        public ReviewRegistrationRequestValidator()
        {
            RuleFor(x => x.RejectionReason)
                .NotEmpty()
                .When(x => !x.IsApproved)
                .WithMessage("Reason must be provided.");
        }
    }
}