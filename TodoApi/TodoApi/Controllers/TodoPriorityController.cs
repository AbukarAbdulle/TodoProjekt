using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListe.Share.DTO;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoPriorityController : ControllerBase
    {
        private readonly TodoContext _context;
        public TodoPriorityController(TodoContext context)
        {
            _context = context;
        }

        // Get all Todo statuses
        // GET: api/TodoPriority
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodoPriorityDTO>>> GetTodoPriority()
        {
            return await _context.TodoPriority
                .Select(x => ItemToDTO(x))
                .ToListAsync();
        }

        // Get single Todo status
        // GET: api/TodoPriority/1
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoPriorityDTO>> GetTodoPriority(int id)
        {
            TodoPriority? todoPriority = await _context.TodoPriority.FindAsync(id);

            if (todoPriority == null)
            {
                return NotFound();
            }

            return ItemToDTO(todoPriority);
        }

        // POST: Add Todo status
        // POST: api/TodoPriority
        [HttpPost]
		public async Task<ActionResult<TodoPriorityDTO>> PostTodoPriority(TodoPriorityDTO todoPriorityDTO)
		{
			if (todoPriorityDTO == null)
			{
				return BadRequest();
			}

			TodoPriority todoPriority = new TodoPriority
			{
				Name = todoPriorityDTO.Name
			};

			_context.TodoPriority.Add(todoPriority);
			await _context.SaveChangesAsync();

			// Log the new priority to confirm it's being created
			Console.WriteLine($"New TodoPriority added: {todoPriority.Name}");

			return CreatedAtAction(
				nameof(GetTodoPriority),
				new { id = todoPriority.Id },
				ItemToDTO(todoPriority));
		}

		// Delete existing TodoPriority
		// DELETE: api/TodoPriority/1
		[HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoPriority(int id)
        {
            TodoPriority? todoPriority = await _context.TodoPriority.FindAsync(id);

            if (todoPriority == null)
            {
                return NotFound();
            }

            _context.TodoPriority.Remove(todoPriority);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Update existing TodoPriority
        // PUT: api/TodoPriority/1
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodoPriority(int id, TodoPriorityDTO todoPriorityDTO)
        {
            if (id != todoPriorityDTO.Id)
            {
                return BadRequest();
            }

            TodoPriority? todoPriority = await _context.TodoPriority.FindAsync(id);
            if (todoPriority == null)
            {
                return NotFound();
            }

            todoPriority.Name = todoPriorityDTO.Name;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) when (!TodoPriorityExists(id))
            {
                return NotFound();
            }

            return NoContent();
        }
        private bool TodoPriorityExists(int id)
        {
            return _context.TodoPriority.Any(e => e.Id == id);
        }


        private static TodoPriorityDTO ItemToDTO(TodoPriority todoPriority) =>
            new TodoPriorityDTO
            {
                Id = todoPriority.Id,
                Name = todoPriority.Name
            };
    }
}
