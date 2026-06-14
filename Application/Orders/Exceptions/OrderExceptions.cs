using Domain.Orders;

namespace Application.Orders.Exceptions;

public class OrderExceptions(OrderId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public OrderId OrderId { get; } = id;
}

public class OrderNotFoundException(OrderId id) 
    : OrderExceptions(id, $"Order with id {id.Value} not found");

public class UserForOrderNotFoundException(Guid userId) 
    : OrderExceptions(OrderId.Empty(), $"User with id {userId} not found. Cannot create order.");

public class GameForOrderNotFoundException(Guid gameId) 
    : OrderExceptions(OrderId.Empty(), $"Game with id {gameId} not found. Cannot add to order.");

public class InvalidOrderStatusException(string status) 
    : OrderExceptions(OrderId.Empty(), $"Status '{status}' is invalid. Allowed statuses: Pending, Completed, Refunded.");

public class OrderUnknownException(OrderId id, Exception innerException) 
    : OrderExceptions(id, "Unknown exception during order operation", innerException);