using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modules.Orders.Orders.Application.Commands.CreateOrder;
using Modules.Orders.Orders.Application.Commands.DeleteOrder;
using Modules.Orders.Orders.Application.Commands.UpdateOrder;
using Modules.Orders.Orders.Application.Queries.GetOrderById;
using Modules.Orders.Orders.Application.Queries.GetOrders;
using Modules.Orders.Orders.API.Models;

namespace Modules.Orders.Orders.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class OrdersController(ISender sender) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? status = null)
    {
        var result = await sender.Send(
            new Queries.GetOrders.Query(page, pageSize, status));
        if (!result.IsSuccess) return BadRequest(result.Error);

        var paged = result.Value;
        return Ok(new PagedResponse<object>
        {
            Items = paged.Items.Cast<object>().ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        });
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var result = await sender.Send(new Queries.GetOrderById.Query(id));
        if (!result.IsSuccess) return NotFound();
        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var command = new CreateOrderCommand(
            request.CustomerName,
            request.ShippingAddress,
            request.Items.Select(i =>
                new CreateOrderItemCommand(i.ProductName, i.Quantity, i.UnitPrice)).ToList());

        var result = await sender.Send(command);
        if (!result.IsSuccess) return UnprocessableEntity(result.Error);

        return CreatedAtAction(nameof(GetOrderById), new { id = result.Value }, null);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrder(Guid id, [FromBody] UpdateOrderRequest request)
    {
        var result = await sender.Send(
            new UpdateOrderCommand(id, request.CustomerName, request.ShippingAddress));
        if (!result.IsSuccess) return BadRequest(result.Error);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(Guid id)
    {
        var result = await sender.Send(new DeleteOrderCommand(id));
        if (!result.IsSuccess) return NotFound();
        return NoContent();
    }
}
