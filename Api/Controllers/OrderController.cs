using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Orders.Commands;
using Domain.Orders;
using Domain.Users;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("orders/v1/[controller]")]
[ApiController]
public class OrderController(
    ISender sender, 
    IOrderQueries orderQueries, 
    IOrderItemQueries orderItemQueries) : ControllerBase
{
    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await orderQueries.GetById(new OrderId(id), cancellationToken);
        return entity.Match<ActionResult<OrderDto>>(
            o => Ok(OrderDto.FromDomainModel(o)),
            () => NotFound()
        );
    }

    [HttpGet("[action]/user/{userId:guid}")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetByUserId([FromRoute] Guid userId, CancellationToken cancellationToken)
    {
        var entities = await orderQueries.GetByUserId(new UserId(userId), cancellationToken);
        return entities.Select(OrderDto.FromDomainModel).ToList();
    }

    [HttpGet("{orderId:guid}/items")]
    public async Task<ActionResult<IReadOnlyList<OrderItemDto>>> GetOrderItems([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        // Перевіряємо чи існує замовлення
        var orderResult = await orderQueries.GetById(new OrderId(orderId), cancellationToken);
        
        return await orderResult.Match<Task<ActionResult<IReadOnlyList<OrderItemDto>>>>(
            async order => 
            {
                var items = await orderItemQueries.GetByOrderId(order.Id, cancellationToken);
                return Ok(items.Select(OrderItemDto.FromDomainModel).ToList());
            },
            () => Task.FromResult<ActionResult<IReadOnlyList<OrderItemDto>>>(NotFound($"Order {orderId} not found"))
        );
    }

    [HttpPost("[action]")]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand
        {
            UserId = request.UserId,
            GameIds = request.GameIds
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<OrderDto>>(
            o => Ok(OrderDto.FromDomainModel(o)),
            e => e.ToObjectResult()
        );
    }

    [HttpPut("[action]/{id:guid}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus([FromRoute] Guid id, [FromBody] UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateOrderStatusCommand
        {
            OrderId = id,
            Status = request.Status
        };

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<OrderDto>>(
            o => Ok(OrderDto.FromDomainModel(o)),
            e => e.ToObjectResult()
        );
    }
}