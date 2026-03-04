using BookList.Application.Dtos.ReviewDtos;

namespace BookList.Application.Interfaces;

public interface IReviewService
{
    Task<IEnumerable<ResponseReviewDto>> GetAllReviewsAsync();
    Task<ResponseReviewDto?> GetReviewByIdAsync(int id);
    Task<IEnumerable<ResponseReviewDto>> GetReviewByBookIdAsync(int bookId);
    Task CreateReviewAsync(CreateReviewDto createReviewDto);
    Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
    Task DeleteReviewAsync(int id);
    Task<double> GetAverageRatingAsync();
}
