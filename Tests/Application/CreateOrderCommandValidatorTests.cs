using FluentValidation.TestHelper;
using RealTimeOrderNotification.Application.Features.Orders.Commands;
using RealTimeOrderNotification.Application.Features.Orders.Validators;

namespace RealTimeOrderNotification.Tests.Application;

public class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_ShouldHaveNoErrors()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Laptop", 999.99m);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyUserId_ShouldHaveError()
    {
        var command = new CreateOrderCommand(Guid.Empty, "Laptop", 999.99m);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.UserId);
    }

    [Fact]
    public void Validate_EmptyProductName_ShouldHaveError()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "", 999.99m);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ProductName);
    }

    [Fact]
    public void Validate_ZeroAmount_ShouldHaveError()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Laptop", 0m);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }

    [Fact]
    public void Validate_NegativeAmount_ShouldHaveError()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Laptop", -10m);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }
}
