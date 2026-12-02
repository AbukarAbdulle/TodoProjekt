using TodoListe.Share.DTO;

namespace TodoListe.Interface
{
	public interface IStatusService
	{
		Task<List<TodoStatusDTO>> GetTodoStatusAsync();
		Task AddTodoStatusAsync(TodoStatusDTO status);
		Task<bool> DeleteTodoStatusAsync(int statusId);
	}
}
