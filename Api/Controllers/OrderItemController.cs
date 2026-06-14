using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Domain.OrderItems;
using Domain.Orders;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("order-items/v1/[controller]")]
[ApiController]
public class OrderItemController(IOrderItemQueries orderItemQueries) : ControllerBase
{
    [HttpGet("[action]/{id:guid}")]
    public async Task<ActionResult<OrderItemDto>> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var entity = await orderItemQueries.GetById(new OrderItemId(id), cancellationToken);
        
        return entity.Match<ActionResult<OrderItemDto>>(
            item => Ok(OrderItemDto.FromDomainModel(item)),
            () => NotFound($"Order item with id {id} not found")
        );
    }

    [HttpGet("[action]/order/{orderId:guid}")]
    public async Task<ActionResult<IReadOnlyList<OrderItemDto>>> GetByOrderId([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        var entities = await orderItemQueries.GetByOrderId(new OrderId(orderId), cancellationToken);
        
        return entities.Select(OrderItemDto.FromDomainModel).ToList();
    }
}