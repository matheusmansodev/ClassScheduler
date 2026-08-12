using ClassScheduler.Domain.Common.ValueObjects;

namespace ClassScheduler.Domain.Identity.Entities;

public class User
{
    public int Id { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTime? LastAccess { get; private set; }

    public User(Email email, string passwordHash)
    {
        Email = email;
        PasswordHash = passwordHash;
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public void SetLastAccess()
    {
        LastAccess = DateTime.Now;
    }
}
