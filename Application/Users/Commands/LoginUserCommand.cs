using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Security.Interfaces;
using Application.Users.Exceptions;
using Application.Users.Models;
using Domain.Users;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Users.Commands;

public record LoginUserCommand : IRequest<Result<AuthResult, UserException>>
{
    public required string Email { get; init; }
    public required string Password { get; init; }
}

public class LoginUserCommandHandler(
    IUserQueries userQueries,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator,
    ILogger<LoginUserCommandHandler> logger)
    : IRequestHandler<LoginUserCommand, Result<AuthResult, UserException>>
{
    public async Task<Result<AuthResult, UserException>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userResult = await userQueries.SearchByEmail(request.Email, cancellationToken);

            return userResult.Match<Result<AuthResult, UserException>>(
                user =>
                {
                    if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                    {
                        return new UserUnknownException(user.Id, new Exception("Invalid credentials.")); 
                    }

                    var token = tokenGenerator.GenerateToken(user);
                    return new AuthResult(token);
                },
                () => new UserNotFoundException(UserId.Empty())
            );
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Помилка під час базового логіну.");
            return new UserUnknownException(UserId.Empty(), exception);
        }
    }
}