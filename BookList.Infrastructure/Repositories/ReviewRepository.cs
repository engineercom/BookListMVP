

using BookList.Domain.Entities;
using BookList.Infrastructure.Context;
using BookList.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookList.Infrastructure.Repositories;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context, IUnitOfWork unitOfWork) : base(context, unitOfWork)
    {
        _context = context;
    }

    public async Task<IEnumerable<Review>> GetReviewsWithBookAsync()
    {
        var response = await _context.Reviews.Include(r => r.Book).ToListAsync();
        return response;
    }

   
     


}
