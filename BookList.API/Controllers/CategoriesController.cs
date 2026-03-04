using BookList.Application.Dtos.BookDtos;
using BookList.Application.Dtos.CategoryDtos;
using BookList.Application.Interfaces;
using BookList.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookList.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
  private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)=>_categoryService = categoryService;

    [HttpGet]
    public async Task<IActionResult> GellAllCategories() => Ok(await _categoryService.GetAllCategoryAsync());
    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateCategoryDto createCategoryDto) {

        await _categoryService.CreateAsync(createCategoryDto);

        return Created();
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)=>Ok( await _categoryService.GetCategoryAsync(id)) ;

    [HttpDelete("{id}")]

    public async Task<IActionResult> DeleteAsync(int id)
    { 
    await _categoryService.DeleteAsync(id);
    
    return NoContent();
    }
    [HttpPut]
    public async Task<IActionResult> UpdateAsync(UpdateCategoryDto updateCategoryDto)
    {
        if (updateCategoryDto is null) return BadRequest();
        await _categoryService.UpdateAsync(updateCategoryDto);
        return NoContent();

    }
}