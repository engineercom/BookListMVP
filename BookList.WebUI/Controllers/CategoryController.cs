using BookList.Application.Dtos.CategoryDtos;
using BookList.WebUI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop.Infrastructure;
using System.Threading.Tasks;

namespace BookList.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoryApiService _categoryApiService;

        public CategoryController(CategoryApiService categoryApiService) => _categoryApiService = categoryApiService;


        public async Task<IActionResult> Index()
        {
            return View(await _categoryApiService.GetAllCategoriesAsync());
        }
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            if (!ModelState.IsValid) { return View(dto); }
            await _categoryApiService.CreateAsync(dto);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryApiService.GetByIdAsync(id);
            if (category is null) return NotFound();
            var dto = new UpdateCategoryDto(category.Id, category.Name);
            return View(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateCategoryDto dto)
        {
            if (!ModelState.IsValid) { return View(dto); }
            var category = await _categoryApiService.GetByIdAsync(dto.Id);
            if (category is null) return NotFound();
          

            await _categoryApiService.UpdateAsync(dto);

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id) {

            var category=await _categoryApiService.GetByIdAsync(id);
            if(category is null) return NotFound();
            return View(category);
        }
        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _categoryApiService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
