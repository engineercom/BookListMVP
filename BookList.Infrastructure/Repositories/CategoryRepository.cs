
using BookList.Domain.Entities;
using BookList.Infrastructure.Context;
using BookList.Infrastructure.Interfaces;

namespace BookList.Infrastructure.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
    {
    }
}
