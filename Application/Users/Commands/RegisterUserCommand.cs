using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Security.Interfaces;
using Application.Users.Exceptions;
using Application.Users.Models;
using Domain.Roles;
using Domain.UserProfiles;
using Domain.Users;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Users.Commands;

public record RegisterUserCommand : IRequest<Result<AuthResult, UserException>>
{
    public required string Email { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
}

public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IUserQueries userQueries,
    IRoleQueries roleQueries,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator,
    ILogger<RegisterUserCommandHandler> logger)
    : IRequestHandler<RegisterUserCommand, Result<AuthResult, UserException>>
{
    public async Task<Result<AuthResult, UserException>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existingUser = await userQueries.SearchByEmail(request.Email, cancellationToken);
            var isEmailTaken = existingUser.Match(u => true, () => false);
            if (isEmailTaken)
            {
                return new UserUnknownException(UserId.Empty(), new Exception("Email is already taken.")); 
            }
            
            var roleResult = await roleQueries.SearchByTitle("User", cancellationToken);
            return await roleResult.Match(
                async role => await ProcessRegistration(request, role, cancellationToken),
                () => Task.FromResult<Result<AuthResult, UserException>>(new UserRoleNotFoundException("User"))
            );
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Помилка під час базової реєстрації.");
            return new UserUnknownException(UserId.Empty(), exception);
        }
    }

    private async Task<Result<AuthResult, UserException>> ProcessRegistration(
        RegisterUserCommand request, Role role, CancellationToken cancellationToken)
    {
        var userEntity = User.New(
            UserId.New(),
            request.Username,
            request.Email,
            passwordHasher.HashPassword(request.Password),
            role.Id);
        
        var user = await userRepository.Add(userEntity, cancellationToken);
        
        var defaultProfile = UserProfile.New(
            UserProfileId.New(),
            user.Id,
            displayName: request.Username,
            bio: string.Empty,
            avatarUrl: string.Empty,
            backgroundUrl: string.Empty
        );
        
        await userProfileRepository.Add(defaultProfile, cancellationToken);
        
        user.Role = role; 
        
        var token = tokenGenerator.GenerateToken(user);
        
        return new AuthResult(token);
    }
}