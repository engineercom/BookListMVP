using BookList.Application.Dtos.BookDtos;
using BookList.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace BookList.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)=>  _bookService = bookService;

    [HttpGet]
    public async Task<IActionResult> GetAllBooks() => Ok(await _bookService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _bookService.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookDto createBookDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _bookService.CreateAsync(createBookDto);
        return Created();
    }
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string author) => Ok(await _bookService.FindByAuthorAsync(author));
    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookService.DeleteAsync(id);
        return NoContent();
    }
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateBookDto updateBookDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _bookService.UpdateAsync(updateBookDto);
        return NoContent();
    }

}