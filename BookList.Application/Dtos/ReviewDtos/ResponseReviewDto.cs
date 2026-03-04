
namespace BookList.Application.Dtos.ReviewDtos;

public record ResponseReviewDto(int Id,string? Comment,int Rating,int BookId,string? BookTitle);

