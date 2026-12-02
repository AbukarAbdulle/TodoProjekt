using TodoListe.Share.DTO;

namespace TodoList.Services
{
    public interface ITodoService
    {
        Task<List<TodoItemDTO>> GetTodoItemsAsync();
        Task AddTodoItemAsync(TodoItemDTO item);
        Task<bool> DeleteTodoItemAsync(int itemId);
        Task UpdateTodoItemAsync(TodoItemDTO item);

    }
}