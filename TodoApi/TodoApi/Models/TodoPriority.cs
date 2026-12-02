using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class TodoPriority
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        public virtual ICollection<TodoItem> TodoItems { get; set; } 
    }
}
