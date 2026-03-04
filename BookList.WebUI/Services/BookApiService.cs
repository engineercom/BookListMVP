using BookList.Application.Dtos.BookDtos;

namespace BookList.WebUI.Services
{
    public class BookApiService
    {
        private readonly HttpClient _httpClient;
        public BookApiService(HttpClient httpClient) => _httpClient = httpClient;
        //GET/api/books
        public async Task<IEnumerable<ResponseBookDto>> GetAllBookAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ResponseBookDto>>("api/books");
        }
        //GET/api/books/search?author=xxx
        public async Task<IEnumerable<ResponseBookDto>> SearchBookAsync(string author)
        {

            return await _httpClient.GetFromJsonAsync<IEnumerable<ResponseBookDto>>($"api/books/search?author={author}");
        }
        //GET/api/books/{id}
        public async Task<ResponseBookDto?> GetByIdAsync(int id)
        {

            return await _httpClient.GetFromJsonAsync<ResponseBookDto>($"api/books/{id}");
        }

        //POST/api/books
        public async Task CreateAsync(CreateBookDto dto)
        {

            var response = await _httpClient.PostAsJsonAsync("api/books",dto);
            response.EnsureSuccessStatusCode();

           
        }
        //PUT/api/books/{id}
        public async Task UpdateAsync(UpdateBookDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/books/{dto.Id}",dto);
            response.EnsureSuccessStatusCode();
        
        }
        //DELETE/api/books/{id}
        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/books/{id}");
            response.EnsureSuccessStatusCode();

        }

    }
}
