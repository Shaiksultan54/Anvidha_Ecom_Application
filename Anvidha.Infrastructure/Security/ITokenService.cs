using Anvidha.Domain.Entities;

namespace Anvidha.Infrastructure.Security
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user, List<string> roles);
        string GenerateRefreshToken();
        int? ValidateRefreshToken(string token);
    }
}