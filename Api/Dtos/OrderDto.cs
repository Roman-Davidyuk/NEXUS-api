using Domain.Orders;

namespace Api.Dtos;
public record OrderDto(
    Guid Id,
    Guid UserId,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt)
{
    public static OrderDto FromDomainModel(Order order)
        => new(
            Id: order.Id.Value,
            UserId: order.UserId.Value,
            TotalAmount: order.TotalAmount,
            Status: order.Status,
            CreatedAt: order.CreatedAt
        );
}

public record CreateOrderRequest(
    Guid UserId,
    List<Guid> GameIds
);

public record UpdateOrderStatusRequest(
    string Status
);