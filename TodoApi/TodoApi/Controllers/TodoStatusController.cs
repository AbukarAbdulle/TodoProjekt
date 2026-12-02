using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListe.Share.DTO;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoStatusController : ControllerBase
    {
        private readonly TodoContext _context;
        public TodoStatusController(TodoContext context)
        {
            _context = context;
        }

        // Get all Todo statuses
        // GET: api/TodoStatus
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoStatusDTO>>> GetTodoStatus()
        {
            return await _context.TodoStatus
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        // Get single Todo status
        // GET: api/TodoStatus/1
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoStatusDTO>> GetTodoStatus(int id)
        {
            TodoStatus? todoStatus = await _context.TodoStatus.FindAsync(id);

            if (todoStatus == null)
            {
                return NotFound();
            }

            return ItemToDTO(todoStatus);
        }

        // POST: Add Todo status
        // POST: api/TodoStatus
        [HttpPost]
        public async Task<ActionResult<TodoStatusDTO>> PostTodoStatus(TodoStatusDTO todoStatusDTO)
        {
#pragma warning disable CS8601 // Possible null reference assignment.
            TodoStatus todoStatus = new()
            {
                Name = todoStatusDTO.Name,
                Description = todoStatusDTO.Description
            };
#pragma warning restore CS8601 // Possible null reference assignment.

            _context.TodoStatus.Add(todoStatus);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetTodoStatus),
                new { id = todoStatus.Id },
                ItemToDTO(todoStatus));
        }

        // Delete existing TodoStatus
        // DELETE: api/TodoStatus/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoStatus(int id)
        {
            TodoStatus? todoStatus = await _context.TodoStatus.FindAsync(id);

            if (todoStatus == null)
            {
                return NotFound();
            }

            _context.TodoStatus.Remove(todoStatus);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Update existing TodoStatus
        // PUT: api/TodoStatus/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodoStatus(int id, TodoStatusDTO todoStatusDTO)
        {
            if (id != todoStatusDTO.Id)
            {
                return BadRequest();
            }

            TodoStatus? todoStatus = await _context.TodoStatus.FindAsync(id);
            if (todoStatus == null)
            {
                return NotFound();
            }

#pragma warning disable CS8601 // Possible null reference assignment.
            todoStatus.Name = todoStatusDTO.Name;
            todoStatus.Description = todoStatusDTO.Description;
#pragma warning restore CS8601 // Possible null reference assignment.

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) when (!TodoStatusExists(id))
            {
                return NotFound();
            }

            return NoContent();
        }
        private bool TodoStatusExists(int id)
        {
            return _context.TodoStatus.Any(e => e.Id == id);
        }


        private static TodoStatusDTO ItemToDTO(TodoStatus todoStatus) =>
            new TodoStatusDTO
            {
                Id = todoStatus.Id,
                Name = todoStatus.Name,
                Description = todoStatus.Description,
            };
    }
}
