

using BookList.Application.Dtos.CategoryDtos;
using BookList.Domain.Entities;

namespace BookList.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<ResponseCategoryDto>> GetAllCategoryAsync();
    Task<ResponseCategoryDto?> GetCategoryAsync(int id);
    Task CreateAsync(CreateCategoryDto createCategoryDto);
    Task UpdateAsync(UpdateCategoryDto updateCategoryDto);
    Task DeleteAsync(int id);

}
