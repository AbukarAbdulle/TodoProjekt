using System.Net.Http.Json;
using TodoListe.Share.DTO;
using TodoListe.Interface;

namespace TodoListe.Services
{
    public class StatusService : IStatusService
    {
		private readonly HttpClient _httpClient;

		public StatusService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<List<TodoStatusDTO>> GetTodoStatusAsync()
		{
			try
			{
				return await _httpClient.GetFromJsonAsync<List<TodoStatusDTO>>("api/TodoStatus") ?? [];
			}
			catch (HttpRequestException ex)
			{
				Console.WriteLine($"Error fetching todos: {ex.Message}");
				return new List<TodoStatusDTO>();
			}

		}

		public async Task AddTodoStatusAsync(TodoStatusDTO status)
		{
			await _httpClient.PostAsJsonAsync("api/TodoStatus", status);
		}

		public async Task<bool> DeleteTodoStatusAsync(int statusId)
		{
			try
			{
				var response = await _httpClient.DeleteAsync($"api/TodoStatus/{statusId}");
				return response.IsSuccessStatusCode;
			}
			catch (HttpRequestException ex)
			{
				Console.WriteLine($"Error deleting todo: {ex.Message}");
				return new bool();
			}
		}

	}
}
