namespace Practice.Domain.Users;

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public UserRole Role { get; private set; }
    public bool Activo { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() { } // EF

    public User(string email, string passwordHash)
    {
        Id = Guid.NewGuid();
        Email = email;
        PasswordHash = passwordHash;
        Role = UserRole.User;
        Activo = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Activo = false;
    }
}
