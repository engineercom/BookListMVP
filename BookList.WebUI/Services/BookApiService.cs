using BookList.Application.Dtos.BookDtos;

namespace BookList.WebUI.Services
{
    public class BookApiService
    {
        private readonly HttpClient _httpClient;
        public BookApiService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<IEnumerable<ResponseBookDto>> GetAllBookAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ResponseBookDto>>("api/books");
        }
        public async Task<IEnumerable<ResponseBookDto>> SearchBookAsync(string author)
        {

            return await _httpClient.GetFromJsonAsync<IEnumerable<ResponseBookDto>>($"api/books/search?author={author}");
        }
    }
}
