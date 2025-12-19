using CRM.Application.DTOs.User;
using FluentValidation;

namespace Nine_CRM_API.Validators
{
    public class UserValidators : AbstractValidator<CreateUserDTO>
    {
        public UserValidators()
        {
            RuleFor(x => x.FullName)
             .NotEmpty().WithMessage("Full name is required");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters");

            RuleFor(x => x.RoleId)
                .Must(r => r == 1 || r == 2)
                .WithMessage("RoleId must be 1 (Admin) or 2 (Employee)");
        }

        public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDTO>
        {
            public UpdateUserDtoValidator()
            {
                RuleFor(x => x.Id)
           .GreaterThan(0).WithMessage("User Id is required");

                RuleFor(x => x.FullName)
                    .NotEmpty().WithMessage("Full name is required");

                RuleFor(x => x.RoleId)
                    .Must(r => r == 1 || r == 2)
                    .WithMessage("RoleId must be 1 (Admin) or 2 (Employee)");
            }

        }
    }
}