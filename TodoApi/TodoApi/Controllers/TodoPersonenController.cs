using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListe.Share.DTO;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoPersonenController : ControllerBase
    {
        private readonly TodoContext _context;
        public TodoPersonenController(TodoContext context)
        {
            _context = context;
        }

        // Get all Todo statuses
        // GET: api/TodoPersonen
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoPersonenDTO>>> GetTodoPersonen()
        {
            return await _context.TodoPersonen
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        // Get single Todo status
        // GET: api/TodoPersonen/1
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoPersonenDTO>> GetTodoPersonen(int id)
        {
            TodoPersonen? todoPersonen = await _context.TodoPersonen.FindAsync(id);

            if (todoPersonen == null)
            {
                return NotFound();
            }

            return ItemToDTO(todoPersonen);
        }
        // POST: Add Todo status

        // POST: api/TodoPersonen
        [HttpPost]
        public async Task<ActionResult<TodoPersonenDTO>> PostTodoPersonen(TodoPersonenDTO todoPersonenDTO)
        {
            TodoPersonen todoPersonen = new TodoPersonen
            {
                Firstname = todoPersonenDTO.Firstname,
                Lastname = todoPersonenDTO.Lastname
            };

            _context.TodoPersonen.Add(todoPersonen);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetTodoPersonen),
                new { id = todoPersonen.Id },
                ItemToDTO(todoPersonen));
        }

		// Delete existing TodoPersonen
		// DELETE: api/TodoPersonen/1
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTodoPersonen(int id)
		{
			TodoPersonen? todoPersonen = await _context.TodoPersonen.FindAsync(id);

			if (todoPersonen == null)
			{
				return NotFound();
			}

			_context.TodoPersonen.Remove(todoPersonen);
			await _context.SaveChangesAsync();

			return NoContent(); // HTTP 204 No Content
		}

		// Update existing TodoPersonen
		// PUT: api/TodoPersonen/1
		[HttpPut("{id}")]
        public async Task<IActionResult> PutTodoPersonen(int id, TodoPersonenDTO todoPersonenDTO)
        {
            if (id != todoPersonenDTO.Id)
            {
                return BadRequest();
            }

            TodoPersonen? todoPersonen = await _context.TodoPersonen.FindAsync(id);
            if (todoPersonen == null)
            {
                return NotFound();
            }

            todoPersonen.Firstname = todoPersonenDTO.Firstname;
            todoPersonen.Lastname = todoPersonenDTO.Lastname;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) when (!TodoPersonenExists(id))
            {
                return NotFound();
            }

            return NoContent();
        }
        private bool TodoPersonenExists(int id)
        {
            return _context.TodoPersonen.Any(e => e.Id == id);
        }


        private static TodoPersonenDTO ItemToDTO(TodoPersonen todoPersonen) =>
            new TodoPersonenDTO
            {
                Id = todoPersonen.Id,
                Firstname = todoPersonen.Firstname,
                Lastname = todoPersonen.Lastname
            };
    }
}