using Microsoft.AspNetCore.Components;
using TodoListe.Share.DTO;
using TodoListe.Share.DTO.Responses;

namespace TodoListe.Pages
{

        public partial class Register
        {
        [Inject]
        protected NavigationManager Navigation { get; set; } = default!;

        public string _errorMessage { get; set; } = "";
        private UserRegistrationRequestDTO _userRegistrationRequestDTO = new();

        public async Task Registration()
            {
                try
                  {
                       RegistrationResponse? response = await _authService.RegisterAsync(_userRegistrationRequestDTO);
                       if (response is { Success: true })
                       {
                           Navigation.NavigateTo("/");
                           return;
                       }

                       // Show the reason the API gave (e.g. email already exists, password rules)
                       List<string?>? errors = response?.Errors;
                       _errorMessage = errors is { Count: > 0 }
                           ? string.Join(" ", errors)
                           : "Registration failed. Please check your input.";
                  }
                catch (HttpRequestException)
                  {
                      _errorMessage = "The server could not be reached. Please try again later.";
                  }
            }
        }
    
}
