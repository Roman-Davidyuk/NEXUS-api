using Domain.Orders;
using Domain.Games;

namespace Domain.OrderItems;

public class OrderItem
{
    public OrderItemId Id { get; }
    public OrderId OrderId { get; private set; }
    public Order? Order { get; }
    
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    
    public decimal PriceAtPurchase { get; private set; } 

    private OrderItem(OrderItemId id, OrderId orderId, GameId gameId, decimal priceAtPurchase)
    {
        Id = id;
        OrderId = orderId;
        GameId = gameId;
        PriceAtPurchase = priceAtPurchase;
    }

    public static OrderItem New(OrderItemId id, OrderId orderId, GameId gameId, decimal priceAtPurchase) =>
        new(id, orderId, gameId, priceAtPurchase);
}