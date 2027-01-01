using eShopFlix.Web.Models;
using System.Net;
using System.Text.Json;

namespace eShopFlix.Web.HttpClients
{
    public class AuthServiceClient
    {
        private readonly HttpClient _httpClient;

        public AuthServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<UserModel?> LoginAsync(LoginModel loginModel)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", loginModel);
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                // The API also returns 400 for model validation errors.
                var error = await response.Content.ReadAsStringAsync();
                if (error == "Invalid email or password.")
                {
                    return null;
                }
            }

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserModel>()
                ?? throw new JsonException("The login response did not contain a user.");
        }


        // SignUpUserAsync method sends a POST request to the "auth/SignUp" endpoint with the provided signUpModel and role.
        public async Task<bool> SignUpUserAsync(SignUpModel signUpModel, string role)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/Auth/SignUp?Role={role}", signUpModel);
            return response.IsSuccessStatusCode;
        }
    }
}
