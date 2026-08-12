namespace ClassScheduler.Application.Identity.Users.Abstractions
{
    public interface IPasswordHasher
    {
        bool Verify(string plainPassword, string passwordHash);
    }
}
