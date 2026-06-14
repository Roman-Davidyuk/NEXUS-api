using Domain.OrderItems;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IOrderItemRepository
{
    Task<Option<OrderItem>> GetByIdWithTracking(OrderItemId id, CancellationToken cancellationToken);
    Task<OrderItem> Add(OrderItem orderItem, CancellationToken cancellationToken);
    Task<OrderItem> Update(OrderItem orderItem, CancellationToken cancellationToken);
    Task<OrderItem> Delete(OrderItem orderItem, CancellationToken cancellationToken);
}