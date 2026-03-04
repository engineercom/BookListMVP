

namespace BookList.Application.Dtos.BookDtos;

public record ResponseBookDto(
    int Id,
    string Title,
    bool IsRead,
    string Author,
    int CategoryId,
    decimal Price,
    double? AverageRating,
    int ReviewCount
    );

