using FluentAssertions;
using FluentValidation.TestHelper;
using Modules.Orders.Orders.Application.Commands.CreateOrder;
using Xunit;

namespace ModularMonolith.UnitTests.Orders.Application;

public class CreateOrderCommandTests
{
    private readonly Validator _validator = new();

    [Fact]
    public void Should_Pass_For_Valid_Command()
    {
        var command = new CreateOrderCommand(
            "John Doe",
            "123 Main St",
            [new CreateOrderItemCommand("Widget", 1, 9.99m)]);

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Fail_When_CustomerName_Empty()
    {
        var command = new CreateOrderCommand(
            "",
            "Address",
            [new CreateOrderItemCommand("Widget", 1, 9.99m)]);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.CustomerName);
    }

    [Fact]
    public void Should_Fail_When_No_Items()
    {
        var command = new CreateOrderCommand("John", "Address", []);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Items);
    }

    [Fact]
    public void Should_Fail_When_Item_Quantity_Zero()
    {
        var command = new CreateOrderCommand(
            "John",
            "Address",
            [new CreateOrderItemCommand("Widget", 0, 9.99m)]);

        var result = _validator.TestValidate(command);
        result.ShouldHaveAnyValidationError();
    }

    [Fact]
    public void Should_Fail_When_ShippingAddress_Empty()
    {
        var command = new CreateOrderCommand(
            "John",
            "",
            [new CreateOrderItemCommand("Widget", 1, 9.99m)]);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ShippingAddress);
    }
}
