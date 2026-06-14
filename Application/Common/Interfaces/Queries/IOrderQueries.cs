using Domain.Orders;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IOrderQueries
{
    Task<IReadOnlyList<Order>> GetAll(CancellationToken cancellationToken);
    Task<Option<Order>> GetById(OrderId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Order>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<Order>> GetSummaryById(OrderId id, CancellationToken cancellationToken);
}