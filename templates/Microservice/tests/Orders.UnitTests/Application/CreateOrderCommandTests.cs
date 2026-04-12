using FluentAssertions;
using FluentValidation.TestHelper;
using Orders.Application.Commands.CreateOrder;
using Xunit;

namespace Orders.UnitTests.Application;

public class CreateOrderCommandTests
{
    private readonly CreateOrderValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_HasNoErrors()
    {
        var command = new CreateOrderCommand("CUST-1",
        [
            new CreateOrderItemDto("P1", "Widget", 2, 9.99m)
        ]);

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyCustomerId_HasError()
    {
        var command = new CreateOrderCommand("",
        [
            new CreateOrderItemDto("P1", "Widget", 1, 5.00m)
        ]);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.CustomerId);
    }

    [Fact]
    public void Validate_WithNoItems_HasError()
    {
        var command = new CreateOrderCommand("CUST-1", []);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact]
    public void Validate_WithZeroQuantity_HasError()
    {
        var command = new CreateOrderCommand("CUST-1",
        [
            new CreateOrderItemDto("P1", "Widget", 0, 5.00m)
        ]);

        var result = _validator.TestValidate(command);
        result.ShouldHaveAnyValidationError();
    }

    [Fact]
    public void Validate_WithNegativePrice_HasError()
    {
        var command = new CreateOrderCommand("CUST-1",
        [
            new CreateOrderItemDto("P1", "Widget", 1, -1.00m)
        ]);

        var result = _validator.TestValidate(command);
        result.ShouldHaveAnyValidationError();
    }
}
