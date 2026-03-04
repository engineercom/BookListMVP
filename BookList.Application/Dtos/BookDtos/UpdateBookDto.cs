

namespace BookList.Application.Dtos.BookDtos;

public record UpdateBookDto(int Id,string Title, string Author,bool IsRead ,int CategoryId,decimal Price);

