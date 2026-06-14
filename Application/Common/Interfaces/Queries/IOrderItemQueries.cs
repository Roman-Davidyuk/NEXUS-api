using Domain.OrderItems;
using Domain.Orders;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IOrderItemQueries
{
    Task<IReadOnlyList<OrderItem>> GetAll(CancellationToken cancellationToken);
    Task<Option<OrderItem>> GetById(OrderItemId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderItem>> GetByOrderId(OrderId orderId, CancellationToken cancellationToken);
}