using System.ComponentModel.DataAnnotations;
using FluentValidation;
using System.Linq;

namespace TodoListe.Share.DTO
{
    public class TodoPriorityDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Geben Sie bitte an ob die Priorität Hoch, Mittel oder Tief ist")]
        [MaxLength(50)]

        public string? Name { get; set; }

		public int ItemId { get; set; }
    }
	//public class TodoPriorityDTOValidator : AbstractValidator<TodoPriorityDTO>
	//{
	//	public TodoPriorityDTOValidator(TodoContext context)
	//	{
	//		this.RuleFor(tdi => tdi.Name)
	//			.NotEmpty().WithMessage("Name is required.")
	//			.MaximumLength(50).WithMessage("Name cannot exceed 50 characters.");
	//	}
	//}
}
