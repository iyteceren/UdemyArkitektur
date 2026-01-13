using Arkitektur.Entity.Entitites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Validators
{
    public class ProjectValidator : AbstractValidator<Project>
    {
        public ProjectValidator()
        {
            RuleFor(p => p.ImageUrl).NotEmpty().WithMessage("ImageUrl boş geçilemez");
            RuleFor(p => p.Title).NotEmpty().WithMessage("Title boş geçilemez");
            RuleFor(p => p.Item1).NotEmpty().WithMessage("Item1 boş geçilemez");
            RuleFor(p => p.Item2).NotEmpty().WithMessage("Item2 boş geçilemez");
            RuleFor(p => p.Item3).NotEmpty().WithMessage("Item3 boş geçilemez");
            RuleFor(p => p.Description).NotEmpty().WithMessage("Açıklama boş geçilemez");
            RuleFor(p => p.CategoryId).NotEmpty().WithMessage("Kategori boş bırakılamaz");
    }
    }
}