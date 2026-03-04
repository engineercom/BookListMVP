

using BookList.Domain.Entities;

namespace BookList.Infrastructure.Interfaces;

public interface IReviewRepository:IRepository<Review>
{
    Task<IEnumerable<Review>> GetReviewsWithBookAsync();
    
    
}
