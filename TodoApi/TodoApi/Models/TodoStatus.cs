using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class TodoStatus
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }

        [MaxLength(100)]
        public string? Description { get; set; }

        public virtual ICollection<TodoItem> TodoItems { get; set; } = new List<TodoItem>();
    }

}
