using FluentValidation;
using RealTimeOrderNotification.Application.Features.Orders.Commands;

namespace RealTimeOrderNotification.Application.Features.Orders.Validators;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId is required.");
        RuleFor(x => x.ProductName).NotEmpty().MaximumLength(200).WithMessage("ProductName is required and must be under 200 characters.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
    }
}
