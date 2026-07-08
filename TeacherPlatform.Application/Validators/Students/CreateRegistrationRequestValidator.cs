using FluentValidation;
using TeacherPlatform.Application.DTOs.Students;

namespace TeacherPlatform.Application.Validators.Students
{
    public class CreateRegistrationRequestValidator : AbstractValidator<CreateRegistrationRequestDto>
    {
        public CreateRegistrationRequestValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MinimumLength(3).MaximumLength(150);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Invalid Phone Number.");

            RuleFor(x => x.ParentPhoneNumber)
                .NotEmpty()
                .Matches(@"^01[0125][0-9]{8}$")
                .WithMessage("Invalid Phone Number.");

            RuleFor(x => x.ParentPhoneNumber)
                .NotEqual(x => x.PhoneNumber)
                .WithMessage("Student Phone Number must be different than Parent Phone Number");

            RuleFor(x => x.StageId).GreaterThan(0);
            RuleFor(x => x.GradeId).GreaterThan(0);
            RuleFor(x => x.BranchId).GreaterThan(0);
            RuleFor(x => x.GroupId).GreaterThan(0);
        }
    }
}