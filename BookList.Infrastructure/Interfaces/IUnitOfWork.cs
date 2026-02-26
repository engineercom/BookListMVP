

namespace BookList.Infrastructure.Interfaces;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync();
}
