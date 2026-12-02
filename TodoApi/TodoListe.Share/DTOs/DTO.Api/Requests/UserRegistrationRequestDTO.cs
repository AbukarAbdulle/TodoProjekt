using System.ComponentModel.DataAnnotations;

namespace TodoListe.Share.DTO
{
    public class UserRegistrationRequestDTO
    {
        [Required(ErrorMessage = "You need a username to register!")]
        [MaxLength(50, ErrorMessage = "You can't have such a long username. Please shorten it!")]
        public string Username { get; set; }

        [EmailAddress]
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
