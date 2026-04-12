using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Modules.Orders.Orders.Application.Commands.CreateOrder;
using Modules.Orders.Orders.Application.Commands.DeleteOrder;
using Modules.Orders.Orders.API.Models;

namespace Modules.Orders.Orders.API.Endpoints;

public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/orders")
            .WithTags("Orders")
            .WithOpenApi();

        group.MapGet("/", async (ISender sender, int page, int pageSize, string? status) =>
        {
            var result = await sender.Send(
                new Application.Queries.GetOrders.Query(page, pageSize, status));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        });

        group.MapGet("/{id:guid}", async (ISender sender, Guid id) =>
        {
            var result = await sender.Send(
                new Application.Queries.GetOrderById.Query(id));
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound();
        });

        group.MapPost("/", async (ISender sender, CreateOrderRequest request) =>
        {
            var command = new CreateOrderCommand(
                request.CustomerName,
                request.ShippingAddress,
                request.Items.Select(i =>
                    new CreateOrderItemCommand(i.ProductName, i.Quantity, i.UnitPrice)).ToList());
            var result = await sender.Send(command);
            return result.IsSuccess
                ? Results.Created($"/api/orders/{result.Value}", null)
                : Results.UnprocessableEntity(result.Error);
        });

        group.MapDelete("/{id:guid}", async (ISender sender, Guid id) =>
        {
            var result = await sender.Send(new DeleteOrderCommand(id));
            return result.IsSuccess ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
