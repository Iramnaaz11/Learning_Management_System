using LMS.Domain.Entities;

namespace LMS.Application.Interfaces.Auth;

public interface ITokenService
{
    string GenerateAccessToken(User user, List<string> roles);
    string GenerateRefreshToken();
}
