using cook_back.DTOs.IngridientDTOs;
using FluentValidation;

namespace cook_back.Validators
{
    public class IngridientRequestValidator : AbstractValidator<IngridientRequest>
    {
        public IngridientRequestValidator()
        {
            RuleFor(i => i.Name)
                .NotEmpty().WithMessage("Ingridient name cannot be empty.")
                .MinimumLength(3).WithMessage("Minimum length is 3.")
                .MaximumLength(100).WithMessage("Maximum length is 100.");
        }
    }
}
