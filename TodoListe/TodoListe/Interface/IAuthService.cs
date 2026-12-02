using TodoListe.Share.DTO;
using TodoListe.Share.DTO.Responses;
using TodoListe.Services;

namespace TodoListe.Interface
{
    public interface IAuthService
    {
        Task<RegistrationResponse?> RegisterAsync(UserRegistrationRequestDTO registerModel);

        Task<AuthResponse?> LoginAsync(UserLoginRequest loginModel);

    }
}
