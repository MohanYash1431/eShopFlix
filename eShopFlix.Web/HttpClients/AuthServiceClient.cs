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
            try
            {
                Console.WriteLine($"🔍 Calling API: {_httpClient.BaseAddress}api/Auth/Login");
                Console.WriteLine($"📧 Email: {loginModel.Email}");

                using var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", loginModel);

                Console.WriteLine($"📊 Response Status: {response.StatusCode}");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"📄 Response: {content}");

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    // The API also returns 400 for model validation errors.
                    if (content == "Invalid email or password.")
                    {
                        Console.WriteLine("❌ Invalid credentials");
                        return null;
                    }
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<UserModel>()
                    ?? throw new JsonException("The login response did not contain a user.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.GetType().Name} - {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"❌ Inner: {ex.InnerException.Message}");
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
