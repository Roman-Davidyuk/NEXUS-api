using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Common;
using Application.Common.Claims;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Security.Interfaces;
using Application.Users.Exceptions;
using Application.Users.Models;
using Domain.Roles;
using Domain.UserProfiles;
using Domain.Users;
using MediatR;
using Microsoft.Extensions.Logging; // 1. Додали імпорт логера

namespace Application.Users.Commands;

public record UserLoginWithGoogleCommand: IRequest<Result<AuthResult, UserException>>
{
    public required string Token { get; init; }
}
public class LoginWithGoogleCommandHandler(
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IUserQueries userQueries,
    ITokenGenerator tokenGenerator,
    IPasswordHasher passwordHasher,
    IRoleQueries roleQueries,
    ILogger<LoginWithGoogleCommandHandler> logger)
    : IRequestHandler<UserLoginWithGoogleCommand, Result<AuthResult, UserException>>
{
    public async Task<Result<AuthResult, UserException>> Handle(UserLoginWithGoogleCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var jwtHandler = new JwtSecurityTokenHandler();
            var googleToken = jwtHandler.ReadJwtToken(request.Token);

            var email = googleToken.Claims.FirstOrDefault(c => c.Type == GoogleClaimTypes.Email)?.Value;

            var user = await userQueries.SearchByEmail(email, cancellationToken);
            return await user.Match(
                async u => await LoginUser(u, cancellationToken),
                async () =>
                {
                    var role = await roleQueries.SearchByTitle("User", cancellationToken);
                    return await role.Match(
                        async r =>
                        {
                            var firstName = googleToken.Claims.FirstOrDefault(c => c.Type == GoogleClaimTypes.GivenName)?.Value;
                            var lastName = googleToken.Claims.FirstOrDefault(c => c.Type == GoogleClaimTypes.FamilyName)?.Value;
                            var username = googleToken.Claims.FirstOrDefault(c => c.Type == GoogleClaimTypes.Name)?.Value;

                            return await RegisterUserByGoogleCredentials(email, firstName, lastName, username, r, cancellationToken);
                        },
                        () => Task.FromResult<Result<AuthResult, UserException>>(new UserRoleNotFoundException("User")));
                }
            );
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Помилка в Handle при розборі Google Token."); 
            return new UserUnknownException(UserId.Empty(), exception);
        }
    }

    private async Task<Result<AuthResult, UserException>> LoginUser(User user, CancellationToken cancellationToken)
    {
        try
        {
            var token = tokenGenerator.GenerateToken(user);
            return new AuthResult(token);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Помилка при генерації токена для існуючого користувача (LoginUser).");
            return new UserUnknownException(UserId.Empty(), exception);
        }
    }

    private async Task<Result<AuthResult, UserException>> RegisterUserByGoogleCredentials(string email,
        string firstName, string lastName, string username, Role role, CancellationToken cancellationToken)
    {
        try
        {
            var entity = User.New(
                UserId.New(),
                username,
                email,
                passwordHasher.HashPassword(Guid.NewGuid().ToString()),
                role.Id);
            
            // 1. Зберігаємо юзера
            var user = await userRepository.Add(entity, cancellationToken);
            
            // 2. Створюємо і зберігаємо дефолтний профіль
            var defaultProfile = UserProfile.New(
                UserProfileId.New(),
                user.Id,
                displayName: username,
                bio: "",
                avatarUrl: "",
                backgroundUrl: ""
            );
            
            await userProfileRepository.Add(defaultProfile, cancellationToken);

            // 3. Прикріплюємо роль ПІСЛЯ бази
            user.Role = role; 
            
            // 4. Генеруємо токен
            var token = tokenGenerator.GenerateToken(user);
            
            return new AuthResult(token);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Помилка при реєстрації НОВОГО користувача через Google.");
            return new UserUnknownException(UserId.Empty(), exception);
        }
    }
}