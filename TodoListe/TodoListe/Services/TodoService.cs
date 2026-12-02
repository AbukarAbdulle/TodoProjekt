using System.Net.Http.Json;
using TodoList.Services;
using TodoListe.Share.DTO;
using TodoListe.Pages;

namespace TodoList.Interface
{

    public class TodoService : ITodoService
    {

        private readonly HttpClient _httpClient;

        public TodoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        private bool isEditMode = false;
        private int editingItemId = 0;
        public async Task<List<TodoItemDTO>> GetTodoItemsAsync()
        {
            try
            {
				return await _httpClient.GetFromJsonAsync<List<TodoItemDTO>>("api/TodoItem") ?? new List<TodoItemDTO>();
			}
			catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error fetching todos: {ex.Message}");
                return new List<TodoItemDTO>(); 
            }

        }

        public async Task AddTodoItemAsync(TodoItemDTO item)
        {
			await _httpClient.PostAsJsonAsync("api/TodoItem", item);
        }
        public async Task UpdateTodoItemAsync(TodoItemDTO item)
        {
            await _httpClient.PutAsJsonAsync($"api/TodoItem/{item.Id}", item);
        }
        public async Task<bool> DeleteTodoItemAsync(int itemId)
		{
            try
            {
                var response = await _httpClient.DeleteAsync($"api/TodoItem/{itemId}");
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