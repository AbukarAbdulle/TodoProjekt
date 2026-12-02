using System.Net.Http.Json;
using TodoListe.Services;
using TodoListe.Share.DTO;
namespace TodoList.Interface
{

	public class PriorityService : IPriorityService
	{

		private readonly HttpClient _httpClient;

		public PriorityService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}



		public async Task<List<TodoPriorityDTO>> GetTodoPrioritysAsync()
		{
			try
			{
				return await _httpClient.GetFromJsonAsync<List<TodoPriorityDTO>>("api/TodoPriority") ?? [];
			}
			catch (HttpRequestException ex)
			{
				Console.WriteLine($"Error fetching todos: {ex.Message}");
				return new List<TodoPriorityDTO>();
			}

		}

        public async Task AddTodoPriorityAsync(TodoPriorityDTO priority)
        {
            await _httpClient.PostAsJsonAsync("api/TodoPriority", priority);
        }

        public async Task<bool> DeleteTodoPriorityAsync(int priorityId)
		{
            try
            {
                var response = await _httpClient.DeleteAsync($"api/TodoPriority/{priorityId}");
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error deleting todo: {ex.Message}");
                return false;
            }
        }


    }
}