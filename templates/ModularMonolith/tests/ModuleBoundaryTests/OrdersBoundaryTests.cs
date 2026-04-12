using FluentAssertions;
using NetArchTest.Rules;
using Xunit;

namespace ModularMonolith.ModuleBoundaryTests;

public class OrdersBoundaryTests
{
    private static readonly System.Reflection.Assembly DomainAssembly =
        typeof(Modules.Orders.Orders.Domain.Aggregates.Order.Order).Assembly;

    private static readonly System.Reflection.Assembly ApplicationAssembly =
        typeof(Modules.Orders.Orders.Application.Commands.CreateOrder.CreateOrderCommand).Assembly;

    private static readonly System.Reflection.Assembly InfrastructureAssembly =
        typeof(Modules.Orders.Orders.Infrastructure.Persistence.OrdersDbContext).Assembly;

    [Fact]
    public void Domain_Should_Not_Reference_Infrastructure()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOn("Modules.Orders.Orders.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Domain_Should_Not_Reference_Application()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOn("Modules.Orders.Orders.Application")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOn("Modules.Orders.Orders.Infrastructure")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Application_Should_Not_Reference_API()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOn("Modules.Orders.Orders.API")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }

    [Fact]
    public void Infrastructure_Should_Not_Reference_API()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn("Modules.Orders.Orders.API")
            .GetResult();

        result.IsSuccessful.Should().BeTrue();
    }
}
