using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orders.Application.Commands.CreateOrder;
using Orders.Application.Commands.DeleteOrder;
using Orders.Application.Commands.UpdateOrder;
using Orders.Application.DTOs;
using Orders.Application.Queries.GetOrderById;
using Orders.Application.Queries.GetOrders;
using Orders.API.Models;

namespace Orders.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class OrdersController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Returns a paginated list of orders, optionally filtered by status.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? status = null,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new GetOrdersQuery(page, pageSize, status), ct);

        if (!result.IsSuccess)
            return BadRequest(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, StatusCodes.Status400BadRequest, detail: result.Error));

        var paged = result.Value;
        return Ok(new PagedResponse<OrderDto>(
            paged.Items, paged.TotalCount, paged.Page, paged.PageSize, paged.TotalPages));
    }

    /// <summary>
    /// Returns a single order by its ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(
        [FromRoute] Guid id, CancellationToken ct = default)
    {
        var result = await sender.Send(new GetOrderByIdQuery(id), ct);

        if (!result.IsSuccess)
            return NotFound(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, StatusCodes.Status404NotFound, detail: result.Error));

        return Ok(result.Value);
    }

    /// <summary>
    /// Creates a new order and returns its ID.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request, CancellationToken ct = default)
    {
        var command = new CreateOrderCommand(
            request.CustomerId,
            request.Items.Select(i => new CreateOrderItemDto(
                i.ProductId, i.ProductName, i.Quantity, i.UnitPrice)).ToList());

        var result = await sender.Send(command, ct);

        if (!result.IsSuccess)
            return UnprocessableEntity(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, StatusCodes.Status422UnprocessableEntity, detail: result.Error));

        return CreatedAtAction(nameof(GetOrderById), new { id = result.Value }, result.Value);
    }

    /// <summary>
    /// Updates an order's status.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateOrder(
        [FromRoute] Guid id,
        [FromBody] UpdateOrderRequest request,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new UpdateOrderCommand(id, request.Status), ct);

        if (!result.IsSuccess)
            return BadRequest(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, StatusCodes.Status400BadRequest, detail: result.Error));

        return NoContent();
    }

    /// <summary>
    /// Deletes an order.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(
        [FromRoute] Guid id, CancellationToken ct = default)
    {
        var result = await sender.Send(new DeleteOrderCommand(id), ct);

        if (!result.IsSuccess)
            return NotFound(ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, StatusCodes.Status404NotFound, detail: result.Error));

        return NoContent();
    }
}
