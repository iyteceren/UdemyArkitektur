using Arkitektur.Entity.Entitites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Validators
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(c => c.CategoryName).NotEmpty().WithMessage("Category name cannot be empty.");
     
            //RuleFor(c => c.Description).MaximumLength(500).WithMessage("Category description cannot exceed 500 characters.");
        }
    }
}
