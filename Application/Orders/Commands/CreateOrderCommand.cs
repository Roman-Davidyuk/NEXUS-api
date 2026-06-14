using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Orders.Exceptions;
using Domain.Games;
using Domain.OrderItems;
using Domain.Orders;
using Domain.Users;
using MediatR;

namespace Application.Orders.Commands;

public record CreateOrderCommand : IRequest<Result<Order, OrderExceptions>>
{
    public required Guid UserId { get; init; }
    public required List<Guid> GameIds { get; init; }
}

public class CreateOrderCommandHandler(
    IOrderRepository orderRepository,
    IOrderItemRepository orderItemRepository,
    IUserQueries userQueries,
    IUserRepository userRepository, 
    IGameQueries gameQueries)
    : IRequestHandler<CreateOrderCommand, Result<Order, OrderExceptions>>
{
    public async Task<Result<Order, OrderExceptions>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        
        // ВИПРАВЛЕНО ТУТ: Використовуємо userRepository з трекінгом замість userQueries!
        var userResult = await userRepository.GetByIdWithTracking(userId, cancellationToken);

        return await userResult.Match<Task<Result<Order, OrderExceptions>>>(
            async user => await ProcessOrderCreation(user, request.GameIds, cancellationToken),
            () => Task.FromResult<Result<Order, OrderExceptions>>(new UserForOrderNotFoundException(request.UserId))
        );
    }

    private async Task<Result<Order, OrderExceptions>> ProcessOrderCreation(
        User user, List<Guid> gameIds, CancellationToken cancellationToken)
    {
        try
        {
            var orderId = OrderId.New();
            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();
            
            foreach (var gameGuid in gameIds.Distinct())
            {
                var gameId = new GameId(gameGuid);
                var gameResult = await gameQueries.GetSummaryById(gameId, cancellationToken);
                
                await gameResult.Match(
                    game =>
                    {
                        totalAmount += game.Price;
                        var orderItem = OrderItem.New(OrderItemId.New(), orderId, game.Id, game.Price);
                        orderItems.Add(orderItem);
                        return Task.CompletedTask;
                    },
                    () => Task.CompletedTask 
                );
            }

            if (!orderItems.Any())
            {
                return new OrderUnknownException(orderId, new Exception("Cannot create an order without valid games."));
            }
            
            if (user.WalletBalance < totalAmount)
            {
                return new OrderUnknownException(orderId, new Exception("Insufficient funds on wallet balance."));
            }
            
            // Тепер, оскільки юзер "відстежується", EF Core побачить цю зміну
            user.SpendFunds(totalAmount);
            await userRepository.Update(user, cancellationToken);

            var order = Order.New(orderId, user.Id, totalAmount);
            await orderRepository.Add(order, cancellationToken);
            
            foreach (var item in orderItems)
            {
                await orderItemRepository.Add(item, cancellationToken);
            }

            return order;
        }
        catch (Exception exception)
        {
            return new OrderUnknownException(OrderId.Empty(), exception);
        }
    }
}