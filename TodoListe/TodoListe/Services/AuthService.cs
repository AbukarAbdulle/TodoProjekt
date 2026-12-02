using System.Net.Http.Json;
using System.Text.Json;
using TodoListe.Services;
using TodoListe.Share.DTO;
using TodoListe.Share.DTO.Responses;
using Microsoft.JSInterop;

namespace TodoListe.Interface
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;

        public AuthService(HttpClient httpClient, IJSRuntime jsRuntime)
        {
            _httpClient = httpClient;
            _jsRuntime = jsRuntime;
        }

        public async Task<RegistrationResponse?> RegisterAsync(UserRegistrationRequestDTO registerModel)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "api/AuthManagement/Register")
            {
                Content = JsonContent.Create(registerModel)
            };
            // Let a 400 through so the error messages from the API can be shown
            request.Options.Set(CustomHttpHandler.AllowErrorResponse, true);

            var response = await _httpClient.SendAsync(request);

            RegistrationResponse? registrationResponse;
            try
            {
                registrationResponse = await response.Content.ReadFromJsonAsync<RegistrationResponse>();
            }
            catch (JsonException)
            {
                // e.g. an automatic validation response with a different format
                return null;
            }

            if (response.IsSuccessStatusCode && registrationResponse?.Token is not null)
            {
                await SaveTokenAsync(registrationResponse.Token);
            }

            return registrationResponse;
        }

        private async Task SaveTokenAsync(string token)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "jwtToken", token);
        }

        public async Task<AuthResponse?> LoginAsync(UserLoginRequest loginModel)
                {
                    var response = await _httpClient.PostAsJsonAsync("api/AuthManagement/Login", loginModel);

                    if (response.IsSuccessStatusCode)
                    {
                        return await
                             response.Content.ReadFromJsonAsync<AuthResponse>();
                    }
                    return null;
                }
            }
        }
