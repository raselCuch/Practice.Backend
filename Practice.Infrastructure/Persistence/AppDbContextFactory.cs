using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Practice.Infrastructure.Persistence;

namespace Practice.Infrastructure.Persistence;

public class AppDbContextFactory
    : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=practice_db;Username=practice_user;Password=practice_pass"
        );

        return new AppDbContext(optionsBuilder.Options);
    }
}
