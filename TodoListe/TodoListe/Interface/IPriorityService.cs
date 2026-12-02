using TodoListe.Share.DTO;

namespace TodoListe.Services
{
	public interface IPriorityService
	{
		Task<List<TodoPriorityDTO>> GetTodoPrioritysAsync();
		Task AddTodoPriorityAsync(TodoPriorityDTO priority);
		Task<bool> DeleteTodoPriorityAsync(int priorityId);
	}
}
