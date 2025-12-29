namespace Practice.Application.Abstractions.Data;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}
