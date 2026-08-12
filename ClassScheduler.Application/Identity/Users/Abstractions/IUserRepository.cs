using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Identity.Entities;

namespace ClassScheduler.Application.Identity.Users.Abstractions
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken);
    }
}
