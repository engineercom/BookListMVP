using BookList.Application.Dtos.ReviewDtos;
using BookList.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookList.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAllReviews()
    {
        var response = await _reviewService.GetAllReviewsAsync();
        return Ok(response);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetReviewById(int id)
    {
        var response = await _reviewService.GetReviewByIdAsync(id);
        if (response is null) return NotFound();
        return Ok(response);
    }
    [HttpPost]
    public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
    {
        await _reviewService.CreateReviewAsync(createReviewDto);
        return Created();
    }
    [HttpPut]
    public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
    {
        await _reviewService.UpdateReviewAsync(updateReviewDto);
        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await _reviewService.DeleteReviewAsync(id);
        return NoContent();
    }

    [HttpGet("book/{bookId}")]
    public async Task<IActionResult> GetReviewByBookId(int bookId)
    {
        var response = await _reviewService.GetReviewByBookIdAsync(bookId);
        if (response is null) return NotFound();
        return Ok(response);
    }
}