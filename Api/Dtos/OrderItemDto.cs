using Domain.OrderItems;

namespace Api.Dtos;

public record OrderItemDto(
    Guid Id,
    Guid OrderId,
    Guid GameId,
    decimal PriceAtPurchase)
{
    public static OrderItemDto FromDomainModel(OrderItem item)
        => new(
            Id: item.Id.Value,
            OrderId: item.OrderId.Value,
            GameId: item.GameId.Value,
            PriceAtPurchase: item.PriceAtPurchase
        );
}