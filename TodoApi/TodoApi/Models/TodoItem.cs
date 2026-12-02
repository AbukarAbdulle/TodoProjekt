using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Description { get; set; }

        public int StatusId { get; set; }
        public TodoStatus? Status { get; set; }

        
        public int PriorityId { get; set; }
        public TodoPriority? Priority { get; set; }

        public string? Secret { get; set; }

        public DateTime DueDate { get; set; }

        public int PersonId { get; set; }
        public TodoPersonen? person { get; set; }

    }
}
