using CRM.Application.DTOs.Contact;
using CRM.Application.DTOs.User;
using FluentValidation;
using Microsoft.Extensions.Primitives;

namespace Nine_CRM_API.Validators
{
    public class ContactValidators : AbstractValidator<ContactDisplayDto>
    {
        public ContactValidators()
        {
            RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId is required");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage("Invalid email format");
        }
    }
    public class UpdateUserDtoValidator:AbstractValidator<UpdateContactDto>
    {
        public UpdateUserDtoValidator()
        {
            RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Contact Id is required");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required");
        }
    }
}
