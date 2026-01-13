using Arkitektur.Entity.Entitites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Validators
{
    public class BannerValidator : AbstractValidator<Banner>
    {
        public BannerValidator() 
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Başlık boş bırakılamaz.");
            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Resim boş bırakılamaz.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.");

        }
    }
}
