

using BookList.Application.Dtos.ReviewDtos;
using BookList.Application.Interfaces;
using BookList.Domain.Entities;
using BookList.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading.Tasks;

namespace BookList.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    public ReviewService(IReviewRepository reviewRepository) => _reviewRepository = reviewRepository;

    public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
    {
        await _reviewRepository.AddAsync(new Review
        {
            Comment = createReviewDto.Comment,
            Rating = createReviewDto.Rating,
            BookId = createReviewDto.BookId
        });
    }

    public async Task DeleteReviewAsync(int id)
    {
        var review = await _reviewRepository.GetByIdAsync(id);
        if (review is null) return;
        await _reviewRepository.DeleteAsync(review);

    }

    public async Task<IEnumerable<ResponseReviewDto>> GetAllReviewsAsync()
    {
        var response = await _reviewRepository.GetReviewsWithBookAsync();
        return response.Select(r => new ResponseReviewDto(r.Id, r.Comment, r.Rating, r.BookId, r.Book?.Title));
    }

    public async Task<IEnumerable<ResponseReviewDto>> GetReviewByBookIdAsync(int bookId)
    {
        var response = await _reviewRepository.GetAll().Where(r => r.BookId == bookId)
            .Select(r => new ResponseReviewDto(r.Id, r.Comment, r.Rating, r.BookId, r.Book.Title)).ToListAsync() ;

        return response; 

    }

    public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
    {
        var response = await _reviewRepository.GetByIdAsync(updateReviewDto.Id);
        if (response == null) return;
        response.Comment = updateReviewDto.Comment;
        response.Rating = updateReviewDto.Rating;
        response.BookId = updateReviewDto.BookId;
        await _reviewRepository.UpdateAsync(response);


    }
    public async Task<double> GetAverageRatingAsync()
    {

        var reviews = _reviewRepository.GetAll();
        if (!reviews.Any()) return 0;

        return Math.Round(reviews.Average(r => r.Rating), 1);

    }

    public async Task<ResponseReviewDto?> GetReviewByIdAsync(int id)
    {
        var response = await _reviewRepository.GetByIdAsync(id);
        return response is null ? null : new ResponseReviewDto(
            response.Id,
            response.Comment,
            response.Rating,
            response.BookId,
            response.Book?.Title);
    }
}
