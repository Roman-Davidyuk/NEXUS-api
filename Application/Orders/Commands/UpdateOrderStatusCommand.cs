using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Orders.Exceptions;
using Domain.Orders;
using MediatR;

namespace Application.Orders.Commands;

public record UpdateOrderStatusCommand : IRequest<Result<Order, OrderExceptions>>
{
    public required Guid OrderId { get; init; }
    public required string Status { get; init; }
}

public class UpdateOrderStatusCommandHandler(IOrderRepository orderRepository)
    : IRequestHandler<UpdateOrderStatusCommand, Result<Order, OrderExceptions>>
{
    private readonly string[] _allowedStatuses = { "Completed", "Refunded" };

    public async Task<Result<Order, OrderExceptions>> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        if (!_allowedStatuses.Contains(request.Status))
            return new InvalidOrderStatusException(request.Status);

        var orderId = new OrderId(request.OrderId);
        var existingOrder = await orderRepository.GetByIdWithTracking(orderId, cancellationToken);

        return await existingOrder.Match<Task<Result<Order, OrderExceptions>>>(
            async order => await UpdateStatus(order, request.Status, cancellationToken),
            () => Task.FromResult<Result<Order, OrderExceptions>>(new OrderNotFoundException(orderId))
        );
    }

    private async Task<Result<Order, OrderExceptions>> UpdateStatus(Order order, string status, CancellationToken cancellationToken)
    {
        try
        {
            if (status == "Completed")
            {
                order.Complete();
            }
            else if (status == "Refunded")
            {
                order.Refund();
            }

            return await orderRepository.Update(order, cancellationToken);
        }
        catch (Exception exception)
        {
            return new OrderUnknownException(order.Id, exception);
        }
    }
}