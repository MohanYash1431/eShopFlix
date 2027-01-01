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
                var logMsg = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] LOGIN ATTEMPT - Email: {loginModel.Email}, API: {baseUrl}api/Auth/Login";
                System.Diagnostics.Debug.WriteLine(logMsg);

                using var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", loginModel);

                var responseBody = await response.Content.ReadAsStringAsync();
                var statusLog = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] RESPONSE - Status: {response.StatusCode}, Body: {responseBody}";
                System.Diagnostics.Debug.WriteLine(statusLog);

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    if (responseBody == "Invalid email or password.")
                    {
                        return null;
                    }
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<UserModel>()
                    ?? throw new JsonException("The login response did not contain a user.");
            }
            catch (Exception ex)
            {
                var errorLog = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] ERROR - {ex.GetType().Name}: {ex.Message} | Inner: {ex.InnerException?.Message}";
                System.Diagnostics.Debug.WriteLine(errorLog);
                throw;
            }
        }


        // SignUpUserAsync method sends a POST request to the "auth/SignUp" endpoint with the provided signUpModel and role.
        public async Task<bool> SignUpUserAsync(SignUpModel signUpModel, string role)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/Auth/SignUp?Role={role}", signUpModel);
            return response.IsSuccessStatusCode;
        }
    }
}
