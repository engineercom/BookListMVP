using BookList.Application.Dtos.ReviewDtos;
using BookList.Application.Interfaces;
using BookList.Application.Services;
using BookList.WebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace BookList.WebUI.Controllers;

public class ReviewController : Controller
{
    private readonly ReviewApiService _reviewApiService;
    private readonly BookApiService _bookApiService;
 

    public ReviewController(ReviewApiService reviewApiService, BookApiService bookApiService)
    {
        _reviewApiService = reviewApiService;
        _bookApiService = bookApiService;
      
    }

    public async Task<IActionResult> Index()
    {
        var reviews = await _reviewApiService.GetAllAsync();
        return View(reviews);
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var books = await _bookApiService.GetAllBookAsync();
        ViewBag.Books = books.Select(b => new SelectListItem
        {
            Text = b.Title,
            Value = b.Id.ToString()

        }).ToList();

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateReviewDto createReviewDto)
    {
        if (!ModelState.IsValid) return View(createReviewDto);

        await _reviewApiService.CreateAsync(createReviewDto);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _reviewApiService.GetByIdAsync(id);
        return View(response);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(UpdateReviewDto updateReviewDto)
    {
        if (!ModelState.IsValid) return View(updateReviewDto);
        await _reviewApiService.UpdateAsync(updateReviewDto);
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _reviewApiService.GetByIdAsync(id);
        return View(response);
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var repsonse = await _reviewApiService.GetByIdAsync(id);
        if (repsonse == null)
        {
            return NotFound();
        }
        await _reviewApiService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

   
}