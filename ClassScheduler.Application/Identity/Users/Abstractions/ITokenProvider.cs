using ClassScheduler.Domain.Identity.Entities;

namespace ClassScheduler.Application.Identity.Users.Abstractions
{
    public interface ITokenProvider
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshTokenValue();
        string HashRefreshToken(string rawToken);
    }
}
