using Domain.Orders;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<Option<Order>> GetByIdWithTracking(OrderId id, CancellationToken cancellationToken);
    Task<Order> Add(Order order, CancellationToken cancellationToken);
    Task<Order> Update(Order order, CancellationToken cancellationToken);
    Task<Order> Delete(Order order, CancellationToken cancellationToken);
}