using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Users.Exceptions;
using Domain.Users;
using MediatR;

namespace Application.Users.Commands;

public record WithdrawFundsCommand : IRequest<Result<User, UserException>>
{
    public required Guid UserId { get; init; }
    public required decimal Amount { get; init; }
}

public class WithdrawFundsCommandHandler(IUserRepository userRepository)
    : IRequestHandler<WithdrawFundsCommand, Result<User, UserException>>
{
    public async Task<Result<User, UserException>> Handle(WithdrawFundsCommand request, CancellationToken cancellationToken)
    {
        var userId = new UserId(request.UserId);
        
        // Отримуємо юзера з Tracking
        var existingUser = await userRepository.GetByIdWithTracking(userId, cancellationToken);

        return await existingUser.Match<Task<Result<User, UserException>>>(
            async user => await Withdraw(user, request.Amount, cancellationToken),
            () => Task.FromResult<Result<User, UserException>>(new UserNotFoundException(userId))
        );
    }

    private async Task<Result<User, UserException>> Withdraw(User user, decimal amount, CancellationToken cancellationToken)
    {
        try
        {
            // Перевірка на достатність коштів перед викликом методу
            if (user.WalletBalance < amount)
            {
                // Ти можеш створити окремий Exception, наприклад InsufficientFundsException
                return new UserUnknownException(user.Id, new Exception("Insufficient funds on wallet balance."));
            }

            // Викликаємо твій доменний метод
            user.SpendFunds(amount);

            // Зберігаємо зміни
            return await userRepository.Update(user, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UserUnknownException(user.Id, exception);
        }
    }
}