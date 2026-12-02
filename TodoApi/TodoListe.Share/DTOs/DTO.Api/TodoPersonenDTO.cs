using System.ComponentModel.DataAnnotations;


namespace TodoListe.Share.DTO
{
    public class TodoPersonenDTO
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Type in your Firstname.")]
        [MaxLength(30, ErrorMessage = "Your Firstname can not be longer than 30 Characters.")]
        public string? Firstname { get; set; }

        [Required(ErrorMessage = "Type in your Lastname.")]
        [MaxLength(30, ErrorMessage = "Your Lastname can not be longer than 30 Characters.")]
        public string? Lastname { get; set; }
    }
}
