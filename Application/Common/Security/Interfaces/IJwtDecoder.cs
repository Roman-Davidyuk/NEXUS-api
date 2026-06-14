using System.Security.Claims;

namespace Application.Common.Security.Interfaces;

public interface IJwtDecoder
{
    IEnumerable<Claim> DecodeToken(string token);
}