using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Orders.Application.Commands.CreateOrder;
using Orders.Application.Commands.DeleteOrder;
using Orders.Application.Commands.UpdateOrder;
using Orders.Application.Queries.GetOrderById;
using Orders.Application.Queries.GetOrders;
using Orders.API.Models;

namespace Orders.API.Endpoints;

public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/v1/orders")
            .WithTags("Orders")
            .WithOpenApi();

        group.MapGet("/", async (
            int page, int pageSize, string? status,
            ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetOrdersQuery(
                page > 0 ? page : 1,
                pageSize > 0 ? pageSize : 10,
                status), ct);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(result.Error);
        })
        .WithName("GetOrders")
        .Produces(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", async (
            Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetOrderByIdQuery(id), ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(result.Error);
        })
        .WithName("GetOrderById")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async (
            CreateOrderRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new CreateOrderCommand(
                request.CustomerId,
                request.Items.Select(i => new CreateOrderItemDto(
                    i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)).ToList());

            var result = await sender.Send(command, ct);

            return result.IsSuccess
                ? Results.Created($"/api/v1/orders/{result.Value}", result.Value)
                : Results.UnprocessableEntity(result.Error);
        })
        .WithName("CreateOrder")
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        group.MapPut("/{id:guid}", async (
            Guid id, UpdateOrderRequest request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new UpdateOrderCommand(id, request.Status), ct);
            return result.IsSuccess ? Results.NoContent() : Results.BadRequest(result.Error);
        })
        .WithName("UpdateOrder")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:guid}", async (
            Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteOrderCommand(id), ct);
            return result.IsSuccess ? Results.NoContent() : Results.NotFound(result.Error);
        })
        .WithName("DeleteOrder")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
