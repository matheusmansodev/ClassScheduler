using ClassScheduler.Domain.Identity.Entities;

namespace ClassScheduler.Application.Identity.Users.Abstractions
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    }
}
