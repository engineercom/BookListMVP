using BookList.Application.Dtos.CategoryDtos;

namespace BookList.WebUI.Services
{
    public class CategoryApiService
    {
        private readonly HttpClient _httpClient;

        public CategoryApiService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<IEnumerable<ResponseCategoryDto>> GetAllCategoriesAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ResponseCategoryDto>>("api/categories");
        }
        public async Task CreateAsync(CreateCategoryDto dto)
        {

            await _httpClient.PostAsJsonAsync("api/categories", dto);
        }
        public async Task<ResponseCategoryDto> GetByIdAsync(int id)
        {

            return await _httpClient.GetFromJsonAsync<ResponseCategoryDto>($"api/categories/{id}");
        }
        public async Task DeleteAsync(int id)
        {

            var response = await _httpClient.DeleteAsync($"api/categories/{id}");
            response.EnsureSuccessStatusCode();
        }
        public async Task UpdateAsync(UpdateCategoryDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/categories",dto);
            response.EnsureSuccessStatusCode();
        
        }

    }
}
