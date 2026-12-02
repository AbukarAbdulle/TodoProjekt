using System.ComponentModel.DataAnnotations;

namespace TodoListe.Share.DTO
{
    public class TodoStatusDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Geben Sie bitte einen Namen für den Todo-Status an.")]
        [MaxLength(50)]

        public string? Name { get; set; }

        [MaxLength(100, ErrorMessage = "Die Beschreibung für den Todo-Status darf nicht länger als 100 Zeichen sein.")]
        public string? Description { get; set; }
    }

}
