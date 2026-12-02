using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class TodoPersonen
    {
        public int Id { get; set; }

        [MaxLength(30)]
        public string? Firstname { get; set; }

        [MaxLength(30)]
        public string? Lastname { get; set; }

        public virtual ICollection<TodoItem> TodoItems { get; set; }
    }
}
