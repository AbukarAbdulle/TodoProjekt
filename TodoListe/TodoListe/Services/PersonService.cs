using System.Net.Http.Json;
using TodoList.Services;
using TodoListe.Share.DTO;
namespace TodoList.Interface
{

	public class PersonService : IPersonService
	{

		private readonly HttpClient _httpClient;

		public PersonService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}
		
		

		public async Task<List<TodoPersonenDTO>> GetTodoPersonsAsync()
		{
			try
			{
				return await _httpClient.GetFromJsonAsync<List<TodoPersonenDTO>>("api/TodoPersonen") ?? new List<TodoPersonenDTO>();
			}
			catch (HttpRequestException ex)
			{
				Console.WriteLine($"Error fetching todos: {ex.Message}");
				return new List<TodoPersonenDTO>();
			}

		}


		public async Task AddTodoPersonAsync(TodoPersonenDTO person)
		{
			await _httpClient.PostAsJsonAsync("api/TodoPersonen", person);
		}

        public async Task<bool> DeleteTodoPersonAsync(int personId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/TodoPersonen/{personId}");
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error deleting person: {ex.Message}");
                return new bool();
            }
        }

    }
}
