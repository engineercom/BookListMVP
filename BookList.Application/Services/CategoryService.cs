
using BookList.Application.Dtos.CategoryDtos;
using BookList.Application.Interfaces;
using BookList.Domain.Entities;
using BookList.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BookList.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categoryRepository;

    public CategoryService(IRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task CreateAsync(CreateCategoryDto createCategoryDto)
    {
        var category = new Category { 
        
        Name=createCategoryDto.Name
        
        };
        await _categoryRepository.AddAsync(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category =await _categoryRepository.GetByIdAsync(id);
        if (category is null) return;
        await _categoryRepository.DeleteAsync(category);
    }

    public async Task<IEnumerable<ResponseCategoryDto>> GetAllCategoryAsync()
    {
        var list = await _categoryRepository.GetAll().ToListAsync();
        return  list.Select(category => new ResponseCategoryDto(category.Id,category.Name)).ToList();
    }

    public async Task<ResponseCategoryDto?> GetCategoryAsync(int id)
    {
      var category=await _categoryRepository.GetByIdAsync(id);
        if (category == null) throw new Exception("Category not found");

        return new ResponseCategoryDto(category.Id, category.Name);
      
     
        
    }

    public async Task UpdateAsync(UpdateCategoryDto updateCategoryDto)
    {
        var category = await _categoryRepository.GetByIdAsync(updateCategoryDto.Id);
        if (category is null) return;
        category.Name = updateCategoryDto.Name;
        await _categoryRepository.UpdateAsync(category);
    }
}
