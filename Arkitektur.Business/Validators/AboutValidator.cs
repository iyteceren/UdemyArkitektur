using Arkitektur.Business.DTOS.AppoinmentDtos;
using Arkitektur.Entity.Entitites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Validators
{
    public class AboutValidator : AbstractValidator<About>
    {
        public AboutValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Email  boþ býrakýlamaz")
                              .EmailAddress().WithMessage("Geöçerli bir email girin");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Ýsim Soyisim boþ býrakýlamaz")
                                       .MinimumLength(3).WithMessage("Ad soyad en az 3 karakter olmalýdýr");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Telefon numarasý boþ býrakýlamaz");
         
        }
    }
}
