using Domain.Users;

namespace Application.Common.Security.Interfaces;

public interface ITokenGenerator
{
    string GenerateToken(User user);
}