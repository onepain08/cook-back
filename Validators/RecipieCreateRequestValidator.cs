using cook_back.DTOs.RecipieDTOs;
using FluentValidation;

namespace cook_back.Validators
{
    public class RecipieCreateRequestValidator : AbstractValidator<RecipieCreateRequest>
    {
        public RecipieCreateRequestValidator()
        {
            RuleFor(r => r.Title)
                .NotEmpty().WithMessage("Title cannot be empty.")
                .MinimumLength(3).WithMessage("Minimum length of the title is 3")
                .MaximumLength(150).WithMessage("Maximum length of the title is 150");

            RuleFor(r => r.Description)
                .NotEmpty().WithMessage("Description cannot be empty.")
                .MinimumLength(3).WithMessage("Minimum length of the description is 3")
                .MaximumLength(1000).WithMessage("Maximum length of the title is 150");

            RuleFor(r => r.IngridientNames)
                .NotEmpty().WithMessage("Ingridients names cannot be empty.")
                .Must(list => list.Count < 51 && list.Count >= 1).WithMessage("Recipie has to have at least 1 ingridient");

            RuleForEach(r => r.IngridientNames)
                .NotEmpty().WithMessage("Ingridients names cannot be empty.")
                .MaximumLength(50).WithMessage("Ingridient name cannot be longer than 50 characters.");


        }
    }
}
