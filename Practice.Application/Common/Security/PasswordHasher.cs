using BCrypt.Net;

namespace Practice.Application.Common.Security;

public class PasswordHasher
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
