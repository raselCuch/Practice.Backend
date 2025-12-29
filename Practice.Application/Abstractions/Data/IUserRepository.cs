using Practice.Domain.Users;

namespace Practice.Application.Abstractions.Data;

public interface IUserRepository
{
    Task<bool> ExistsByEmail(string email);
    void Add(User user);
}
