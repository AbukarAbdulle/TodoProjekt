using System.ComponentModel.DataAnnotations;

namespace TodoListe.Share.DTO;

public class UserLoginRequest
{
    [Required]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}
