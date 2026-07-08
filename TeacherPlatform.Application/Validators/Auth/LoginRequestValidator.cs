using FluentValidation;
using TeacherPlatform.Application.DTOs.Auth;

namespace TeacherPlatform.Application.Validators.Auth
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.PhoneNumber)
                 .NotEmpty()
                 .Matches(@"^01[0125][0-9]{8}$")
                 .WithMessage("Invalid phone number");

            RuleFor(x => x.Pin)
                .NotEmpty()
                .Length(4)
                .Matches(@"^\d{4}$")
                .WithMessage("Pin is not valid");
        }
    }
}
