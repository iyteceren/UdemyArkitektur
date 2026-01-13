

using Arkitektur.Entity.Entitites;
using FluentValidation;

namespace Arkitektur.Business.Validators;

public class ChooseValidator : AbstractValidator<Choose>
{
    public ChooseValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Title is required.");
        //  .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");
        //  .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
        RuleFor(x => x.Icon).NotEmpty().WithMessage("Icon is required.");
                         //   .MaximumLength(100).WithMessage("Icon cannot exceed 100 characters.");
    }
}
