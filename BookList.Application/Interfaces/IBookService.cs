using BookList.Application.Dtos.BookDtos;
using BookList.Domain.Entities;
using System.Linq.Expressions;


namespace BookList.Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<ResponseBookDto>> GetAllAsync();
        Task<IEnumerable<ResponseBookDto>> FindByAuthorAsync(string author);
        Task<ResponseBookDto> GetByIdAsync(int id);
        Task CreateAsync(CreateBookDto createBookDto);
        Task UpdateAsync(UpdateBookDto updateBookDto);
        Task DeleteAsync(int id);
    }
}
