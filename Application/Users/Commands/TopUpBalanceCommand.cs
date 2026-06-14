using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Users.Exceptions;
using Domain.Users;
using MediatR;

namespace Application.Users.Commands;

public record TopUpBalanceCommand : IRequest<Result<User, UserException>>
{
    public required Guid UserId { get; init; }
    public required decimal Amount { get; init; }
}

public class TopUpBalanceCommandHandler(IUserRepository userRepository)
    : IRequestHandler<TopUpBalanceCommand, Result<User, UserException>>
{
    public async Task<Result<User, UserException>> Handle(TopUpBalanceCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        
        // Отримуємо юзера з Tracking, щоб зміни збереглися в БД
        var existingUser = await userRepository.GetByIdWithTracking(userId, cancellationToken);

        return await existingUser.Match<Task<Result<User, UserException>>>(
            async user => await TopUp(user, request.Amount, cancellationToken),
            () => Task.FromResult<Result<User, UserException>>(new UserNotFoundException(userId))
        );
    }

    private async Task<Result<User, UserException>> TopUp(User user, decimal amount, CancellationToken cancellationToken)
    {
        try
        {
            user.TopUpBalance(amount);
            
            return await userRepository.Update(user, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserUnknownException(user.Id, exception);
        }
    }
}