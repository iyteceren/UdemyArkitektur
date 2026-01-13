using Arkitektur.Entity.Entitites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Validators
{
    public class FeatureValidator : AbstractValidator<Feature>
    {
        public FeatureValidator() 
        {
            RuleFor(f => f.Title).NotEmpty().WithMessage("Title is required.");
            //   .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");
            RuleFor(f => f.Description).NotEmpty().WithMessage("Description is required.");
            //      .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
            RuleFor(f => f.BackgroundImage).NotEmpty().WithMessage("BackgroundImage is required.");
            //          .MaximumLength(200).WithMessage("BackgroundImage cannot exceed 200 characters.");
            RuleFor(f => f.Icon).NotEmpty().WithMessage("Icon is required.");
                             //   .MaximumLength(100).WithMessage("Icon cannot exceed 100 characters.");
        }
    }
}
