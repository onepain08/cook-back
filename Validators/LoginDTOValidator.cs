using cook_back.DTOs.UserDtos;
using FluentValidation;

namespace cook_back.Validators
{
    public class LoginDTOValidator : AbstractValidator<LoginDTO>
    {
        public LoginDTOValidator()
        {
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage("Username cannot be empty.");

            RuleFor(u => u.Password)
                .NotEmpty().WithMessage("Password cannot be empty.");


        }
    }
}
