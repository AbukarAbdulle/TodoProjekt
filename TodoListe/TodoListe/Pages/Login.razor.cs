using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using TodoListe.Share.DTO;
using TodoListe.Interface;

namespace TodoListe.Pages
{
    public partial class Login
    {
        [Inject]
        protected NavigationManager Navigation { get; set; } = default!;

        public string _errorMessage { get; set; } = "";
        public UserLoginRequest login = new UserLoginRequest();

        public async Task HandleLogin()
        {
            try
            {
                var response = await _authService.LoginAsync(login);
                if (response != null)
                {
                    await JSRuntime.InvokeVoidAsync("localStorage.setItem", "jwtToken", response.Token);
                    Navigation.NavigateTo("/");
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }

            _errorMessage = "Login failed. Please check credentials.";
        }

    }
}
