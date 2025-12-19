using CRM.Application.DTOs.Order;
using FluentValidation;

namespace Nine_CRM_API.Validators
{
    public class OrderValidators:AbstractValidator<OrderCreateDTO>
    {
        public OrderValidators()
        {

            RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("CustomerId is required");

            RuleFor(x => x.Items)
                .NotEmpty().WithMessage("Order must contain at least one item");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductName)
                    .NotEmpty().WithMessage("Product name is required");

                item.RuleFor(i => i.Quantity)
                    .GreaterThan(0).WithMessage("Quantity must be greater than 0");

                item.RuleFor(i => i.Price)
                    .GreaterThan(0).WithMessage("Price must be greater than 0");
            });
        }
    }
}
