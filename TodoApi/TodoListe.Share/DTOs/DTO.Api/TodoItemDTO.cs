using FluentValidation;
using System.ComponentModel.DataAnnotations;


namespace TodoListe.Share.DTO
{
    public class TodoItemDTO
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Geben Sie bitte einen Todo-Namen an.")]
        [MaxLength(50, ErrorMessage = "Der Todo-Name darf nicht länger als 50 Zeichen sein.")]
        public string? Name { get; set; }


        [MaxLength(100, ErrorMessage = "Die Todo-Beschreibung darf nicht länger als 100 Zeichen sein.")]
        public string? Description { get; set; }


        [Required(ErrorMessage = "Geben Sie bitte einen Todo-Status an.")]
        public int StatusId { get; set; }


        [Required(ErrorMessage = "Geben Sie bitte eine Todo-Priorität an.")]
        [Range(1, 3, ErrorMessage = "Die Todo-Priorität darf nur die Werte 1, 2 oder 3 haben.")]
        public int PriorityId { get; set; }
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Geben Sie bitte die zugehörige Personen-ID an.")]
        public int PersonId { get; set; }

        public int EditId { get; set; }

        public bool IsCompleted { get; set; }
    }
    //public class TodoItemDTOValidator : AbstractValidator<TodoItemDTO>
    //{
    //    public TodoItemDTOValidator(TodoContext context)
    //    {
    //        this.RuleFor(tdi => tdi.StatusId) context.TodoStatus.Any(TodoStatus => TodoStatus.Id == StatusId))
    //            .WithMessage("Der Todo-Status mit der Id {PropertyValue} existiert nicht.");

    //        this.RuleFor(tdi => tdi.PersonId)
    //            .Must(StatusId =>
    //            .Must(PersonenId => context.TodoPersonen.Any(TodoPersonen => TodoPersonen.Id == PersonenId))
    //            .WithMessage("Die Person mit dem Namen {PropertyValue} existiert nicht.");
    //    }
    //}
}
