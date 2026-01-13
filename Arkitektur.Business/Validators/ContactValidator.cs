using Arkitektur.Entity.Entitites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arkitektur.Business.Validators
{
    public class ContactValidator : AbstractValidator<Contact>
    {
        public ContactValidator() 
        {
            RuleFor(c => c.Address)
                .NotEmpty().WithMessage("Address is required.");
            // .MaximumLength(200).WithMessage("Address cannot exceed 200 characters.");
            RuleFor(c => c.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.");
            //.Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone number format is invalid.");
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email is required.");
             //   .EmailAddress().WithMessage("Email format is invalid.");
            // .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");
            RuleFor(c => c.MapUrl)
                .NotEmpty().WithMessage("Map URL is required.");
               // .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute)).WithMessage("Map URL format is invalid.");
        }
    }
}
