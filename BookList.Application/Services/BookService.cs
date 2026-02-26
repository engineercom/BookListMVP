using BookList.Application.Dtos.BookDtos;
using BookList.Application.Interfaces;
using BookList.Domain.Entities;
using BookList.Infrastructure.Interfaces;


namespace BookList.Application.Services;

public class BookService : IBookService
{
    private readonly IRepository<Book> _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async  Task CreateAsync(CreateBookDto createBookDto)
    {
        var book = new Book { 
        Title= createBookDto.Title,
        Author= createBookDto.Author,
        CategoryId= createBookDto.CategoryId,
        IsRead=false
         };

        await _bookRepository.AddAsync(book);

    }

    public async Task DeleteAsync(int id)
    {
       var book=await  _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            return;
        }
       await  _bookRepository.DeleteAsync(book);
    }

    public async Task<IEnumerable<ResponseBookDto>> FindByAuthorAsync(string author)
    {
        var books=await  _bookRepository.FindAsync(b => b.Author.ToLower().Contains(author.ToLower()));
        return books.Select(book => new ResponseBookDto(book.Id, book.Title, book.IsRead, book.Author, book.CategoryId))
            .ToList();
    }

    public async Task<IEnumerable<ResponseBookDto>> GetAllAsync()
    {
        var books=await _bookRepository.GetAllAsync();
        var responseBookDtos = books.Select(book => new ResponseBookDto(book.Id, book.Title, book.IsRead, book.Author, book.CategoryId));
          

       return responseBookDtos;
    }

    public async Task<ResponseBookDto> GetByIdAsync(int id)
    {
        var book=await  _bookRepository.GetByIdAsync(id);
        if (book == null)
        {
            throw new Exception("Book not found");
        }
        var responseBookDto = new ResponseBookDto(book.Id, book.Title, book.IsRead, book.Author, book.CategoryId);
       
        return responseBookDto;

    }

    public async Task UpdateAsync(UpdateBookDto updateBookDto)
    {
        var book =await  _bookRepository.GetByIdAsync(updateBookDto.Id);
        if (book == null)
        {
            return;
        }
        book.Title = updateBookDto.Title;
        book.Author = updateBookDto.Author;
        book.CategoryId = updateBookDto.CategoryId;
        book.IsRead=updateBookDto.IsRead;
        await _bookRepository.UpdateAsync(book);
    }
}
