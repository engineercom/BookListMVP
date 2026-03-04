using BookList.Application.Dtos.BookDtos;
using BookList.Application.Dtos.CategoryDtos;
using BookList.Application.Dtos.ReviewDtos;
using BookList.WebUI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookList.WebUI.Controllers
{
    public class BookController : Controller
    {
        private readonly BookApiService _bookApiService;
        private readonly ReviewApiService _reviewApiService;

        public BookController(BookApiService bookApiService, ReviewApiService reviewApiService)
        {
            _bookApiService = bookApiService;
            _reviewApiService = reviewApiService;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookApiService.GetAllBookAsync();
            return View(books);
        }
        public async Task<IActionResult> Details(int id)
        {
            var book = await _bookApiService.GetByIdAsync(id);
            var reviews = await _reviewApiService.GetByBookIdAsync(id);
            ViewBag.Reviews =reviews;
            if (book is null) return NotFound();

            return View(book);

        }
        [HttpPost]
        public async Task<IActionResult> Search(string author)
        {
            var books = await _bookApiService.SearchBookAsync(author);
            return View(nameof(Index), books);

        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookDto dto)
        {

            if (!ModelState.IsValid) return View(dto);

            await _bookApiService.CreateAsync(dto);
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _bookApiService.GetByIdAsync(id);
            if (book is null) return NotFound();
            var dto = new UpdateBookDto(book.Id, book.Title, book.Author, false, book.CategoryId, book.Price);

            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(UpdateBookDto dto)
        {

            if (!ModelState.IsValid) return View(dto);


            await _bookApiService.UpdateAsync(dto);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookApiService.DeleteAsync(id);
            return RedirectToAction("Index");

        }

    }
}
