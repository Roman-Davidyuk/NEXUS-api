using Domain.Users;

namespace Api.Dtos;

public record UserDto(
    Guid Id,
    string Username,
    string Email,
    decimal WalletBalance,
    DateTime CreatedAt,
    Guid RoleId,
    RoleDto? Role)
{
    public static UserDto FromDomainModel(User user)
        => new(
            Id: user.Id.Value,
            Username: user.Username,
            Email: user.Email,
            WalletBalance: user.WalletBalance,
            CreatedAt: user.CreatedAt,
            RoleId: user.RoleId.Value,
            Role: user.Role is null ? null : RoleDto.FromDomainModel(user.Role));
}

public record CreateUserDto(
    string Username,
    string Email,
    string Password
);

public record UserUpdateRoleDto(
    Guid RoleId,
    Guid UserId
);

public record TokenDto(
    string Token
);

public record RefreshTokenDto(
    Guid UserId,
    string RefreshToken
);

public record GoogleLoginRequest(
    string Token
);

public record StandardLoginRequest(string Email, string Password);
public record StandardRegisterRequest(string Username, string Email, string Password);


public class TopUpBalanceRequest
{
    public required decimal Amount { get; init; }
}


public class WithdrawFundsRequest
{
    public required decimal Amount { get; init; }
}