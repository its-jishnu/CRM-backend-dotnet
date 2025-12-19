using CRM.Application.DTOs.Customer;
using FluentValidation;

namespace Nine_CRM_API.Validators
{
    public class CustomerValidators : AbstractValidator<CustomerCreateDTO>
    {
        public CustomerValidators()
        {
            RuleFor(x => x.Name)
             .NotEmpty().WithMessage("Customer name is required");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Phone number is required");

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage("Invalid email format");
        }
    }
    public class CustomerUpdateDtoValidator : AbstractValidator<CustomerUpdateDTO>
    {
        public CustomerUpdateDtoValidator()
        {
            RuleFor(x => x.Id)
           .GreaterThan(0).WithMessage("Customer Id is required");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Customer name is required");
        }
    }
}