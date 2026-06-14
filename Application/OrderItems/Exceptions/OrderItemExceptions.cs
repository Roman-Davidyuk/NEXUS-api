using Domain.OrderItems;

namespace Application.OrderItems.Exceptions;

public class OrderItemExceptions(OrderItemId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public OrderItemId OrderItemId { get; } = id;
}

public class OrderItemNotFoundException(OrderItemId id) 
    : OrderItemExceptions(id, $"Order item with id {id.Value} not found");

public class OrderItemUnknownException(OrderItemId id, Exception innerException) 
    : OrderItemExceptions(id, "Unknown exception during order item operation", innerException);