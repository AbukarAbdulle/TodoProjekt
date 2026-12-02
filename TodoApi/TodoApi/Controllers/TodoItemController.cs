using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;
using TodoListe.Share.DTO;


namespace TodoApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemController : ControllerBase
    {
        private readonly TodoContext _context;
        public TodoItemController(TodoContext context)
        {
            _context = context;
        }
        // Get all Todo items
        // GET: api/TodoItem
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItem()
        {
            return await _context.TodoItem
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        // Get single Todo item
        // GET: api/TodoItem/1
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDTO>> GetTodoItem(int id)
        {
            TodoItem? todoItem = await _context.TodoItem.FindAsync(id);

            if (todoItem == null)
            {
                return NotFound();
            }

            return ItemToDTO(todoItem);
        }
        // Get all Todo statuses
        // GET: api/TodoStatus

        [HttpGet("King")]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItemPriority()
        {
            return await _context.TodoItem
                .Where(x => x.Id == 1)
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        [HttpGet("Status/{statusName}")]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItemsByStatus(string statusName)
        {
            return await _context.TodoItem
                .Where(x => x.StatusId ==
                    _context.TodoStatus
                        .Where(y => y.Name == statusName)
                        .Select(y => y.Id).FirstOrDefault())
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }
        [HttpGet("Due/{daysTillDue}")]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItemsByDate(double daysTillDue)
        {
            DateTime today = DateTime.Now;
            DateTime dueDate = today.AddDays(daysTillDue);

            dueDate = new DateTime(dueDate.Year, dueDate.Month, dueDate.Day);

            return await _context.TodoItem
                .Where(x => x.DueDate <= dueDate)
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        [HttpGet("Person/{PersonenName}")]
        public async Task<ActionResult<IEnumerable<TodoItemDTO>>> GetTodoItemsByName(string personenName)
        {
            return await _context.TodoItem
                .Where(x => x.PersonId ==
                    _context.TodoPersonen
                        .Where(y => y.Firstname == personenName)
                        .Select(y => y.Id).FirstOrDefault())
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        // POST: Add Todo item
        // POST: api/TodoItem
        [HttpPost]
        public async Task<ActionResult<TodoItemDTO>> PostTodoItem(TodoItemDTO todoItemDTO)
        {
			try
			{
				TodoItem todoItem = new TodoItem
				{
					Name = todoItemDTO.Name,
					Description = todoItemDTO.Description,
					StatusId = todoItemDTO.StatusId,
					PriorityId = todoItemDTO.PriorityId,
					PersonId = todoItemDTO.PersonId,
					DueDate = todoItemDTO.DueDate
				};

				_context.TodoItem.Add(todoItem);
				await _context.SaveChangesAsync();

				return CreatedAtAction(
					nameof(GetTodoItem),
					new { id = todoItem.Id },
					ItemToDTO(todoItem));
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Error creating TodoItem: {ex.Message}");
				return BadRequest("Could not create TodoItem.");
			}
		}

        // Update existing TodoItem
        // PUT: api/TodoItem/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodoItem(int id, [FromBody] TodoItemDTO updatedItem)
        {
            var existingItem = await _context.TodoItem.FindAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }

            existingItem.Name = updatedItem.Name;
            existingItem.Description = updatedItem.Description;
            existingItem.PersonId = updatedItem.PersonId;
            existingItem.PriorityId = updatedItem.PriorityId;
            existingItem.StatusId = updatedItem.StatusId;
            existingItem.DueDate = updatedItem.DueDate;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Delete existing TodoItem
        // DELETE: api/TodoItem/1
        [HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTodoItem(int id)
		{
			var todoItem = await _context.TodoItem.FindAsync(id);
			if (todoItem == null)
			{
				return NotFound();
			}

			_context.TodoItem.Remove(todoItem);
			await _context.SaveChangesAsync();

			return NoContent();
		}


		private bool TodoItemExists(int id)
        {
            return _context.TodoItem.Any(e => e.Id == id);
        }


        private static TodoItemDTO ItemToDTO(TodoItem todoItem) =>
            new TodoItemDTO
            {
                Id = todoItem.Id,
                Name = todoItem.Name,
                Description = todoItem.Description,
                StatusId = todoItem.StatusId,
                PriorityId = todoItem.PriorityId,
                PersonId = todoItem.PersonId,
                DueDate = todoItem.DueDate
            };
    }
}
