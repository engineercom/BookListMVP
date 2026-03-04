

using BookList.Domain.Entities;
using BookList.Infrastructure.Context;
using BookList.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookList.Infrastructure.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
 
    public BookRepository(AppDbContext context, IUnitOfWork unitOfWork):base(context, unitOfWork)
    {

    }

}
