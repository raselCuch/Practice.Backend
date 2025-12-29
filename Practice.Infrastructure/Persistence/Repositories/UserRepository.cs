using Microsoft.EntityFrameworkCore;
using Practice.Application.Abstractions.Data;
using Practice.Domain.Users;

namespace Practice.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByEmail(string email)
    {
        return await _context.Users.AnyAsync(x => x.Email == email);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }
}
