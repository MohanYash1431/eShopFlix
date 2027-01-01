using eShopFlix.Web.Models;
using System.Net;
using System.Text.Json;
using System.Diagnostics;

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
            try
            {
                var baseUrl = _httpClient.BaseAddress?.ToString() ?? "Unknown";
                System.Diagnostics.Debug.WriteLine($"🔍 [{DateTime.UtcNow:HH:mm:ss}] LOGIN: Email={loginModel.Email}, URL={baseUrl}auth/Login");

                using var response = await _httpClient.PostAsJsonAsync("auth/Login", loginModel);

                var responseBody = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"📊 [{DateTime.UtcNow:HH:mm:ss}] STATUS: {(int)response.StatusCode} - {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"📝 [{DateTime.UtcNow:HH:mm:ss}] BODY: {responseBody}");

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    if (responseBody == "Invalid email or password.")
                    {
                        return null;
                    }
                    // If we get 400 but not the expected message, something else is wrong
                    System.Diagnostics.Debug.WriteLine($"⚠️ [{DateTime.UtcNow:HH:mm:ss}] 400 BAD REQUEST with unexpected body: {responseBody}");
                    return null;
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<UserModel>()
                    ?? throw new JsonException("The login response did not contain a user.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ [{DateTime.UtcNow:HH:mm:ss}] {ex.GetType().Name}: {ex.Message}");
                throw;
            }
        }


        // SignUpUserAsync method sends a POST request to the "auth/SignUp" endpoint with the provided signUpModel and role.
        public async Task<bool> SignUpUserAsync(SignUpModel signUpModel, string role)
        {
            var response = await _httpClient.PostAsJsonAsync($"auth/SignUp?Role={role}", signUpModel);
            return response.IsSuccessStatusCode;
        }
    }
}
