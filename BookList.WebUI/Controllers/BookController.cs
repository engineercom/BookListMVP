using BookList.WebUI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookList.WebUI.Controllers
{
    public class BookController : Controller
    {
        private readonly BookApiService _bookApiService;

        public BookController(BookApiService bookApiService)
        {
            _bookApiService = bookApiService;
        }

        public async Task<IActionResult> Index()
        {
            var books=await _bookApiService.GetAllBookAsync();
            return View(books);
        }
        [HttpPost]
        public async Task<IActionResult> Search(string author)
        { 
        var books= await _bookApiService.SearchBookAsync(author);
            return View(nameof(Index),books);
        
        }
    }
}
