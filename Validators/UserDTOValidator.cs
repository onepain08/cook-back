using cook_back.DTOs.UserDtos;
using FluentValidation;

namespace cook_back.Validators
{
    public class UserDTOValidator : AbstractValidator<UserDto>
    {
        public UserDTOValidator()
        {
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(3).WithMessage("Name must be at leas 3 characters long.")
                .MaximumLength(20).WithMessage("Name cannot exceed 20 characters.");

            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(u => u.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password has to be 8 or more characters, up to 100.")
                .MaximumLength(100).WithMessage("Password cannot exceed 100 characters");
        }
    }
}
