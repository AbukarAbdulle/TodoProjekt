using TodoListe.Share.DTO;
namespace TodoList.Services
{
	public interface IPersonService
	{
		Task<List<TodoPersonenDTO>> GetTodoPersonsAsync();
		Task AddTodoPersonAsync(TodoPersonenDTO person);
		Task<bool> DeleteTodoPersonAsync(int personId);
	}
}