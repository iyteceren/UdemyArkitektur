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
    public class AppointmentValidator : AbstractValidator<Appointment>
    {
        public AppointmentValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email  boş bırakılamaz")
                              .EmailAddress().WithMessage("Geöçerli bir email girin");

            RuleFor(x => x.NameSurname).NotEmpty().WithMessage("İsim Soyisim boş bırakılamaz")
                                       .MinimumLength(3).WithMessage("Ad soyad en az 3 karakter olmalıdır");
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Telefon numarası boş bırakılamaz");
            RuleFor(x=>x.Message).NotEmpty().WithMessage("Mesaj boş bırakılamaz")
                                       .MaximumLength(500).WithMessage("Mesaj en fazla 500 karakter olabilir"); 
            RuleFor(x => x.AppointmentDate).NotEmpty().WithMessage("Tarih boş bırakılamaz");
            RuleFor(x => x.ServiceName).NotEmpty().WithMessage("servis türü boş bırakılamaz");
        }
    }
}
