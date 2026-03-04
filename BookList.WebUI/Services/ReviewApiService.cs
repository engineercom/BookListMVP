using BookList.Application.Dtos.ReviewDtos;

namespace BookList.WebUI.Services;

public class ReviewApiService
{
    private readonly HttpClient _httpClient;

    public ReviewApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task CreateAsync(CreateReviewDto dto)
    {

        var response = await _httpClient.PostAsJsonAsync("api/reviews", dto);
        response.EnsureSuccessStatusCode();
      
    }
    public async Task DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/reviews/{id}");
        response.EnsureSuccessStatusCode();
    
    }
    public async Task<IEnumerable<ResponseReviewDto>> GetAllAsync()
    { 
    
    return await _httpClient.GetFromJsonAsync<IEnumerable<ResponseReviewDto>>("api/reviews");
    }
    public async Task<ResponseReviewDto?> GetByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ResponseReviewDto>($"api/reviews/{id}");
    }

    public async Task UpdateAsync(UpdateReviewDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync("api/reviews",dto);
        response.EnsureSuccessStatusCode();
    }
    public async Task<List<ResponseReviewDto>> GetByBookIdAsync(int bookId)
    {
        return await _httpClient.GetFromJsonAsync<List<ResponseReviewDto>>($"api/reviews/book/{bookId}");
    }
}
