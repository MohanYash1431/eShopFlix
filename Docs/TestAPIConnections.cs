using System.Net;
using System.Text.Json;

// Test script to verify API connections
var handler = new HttpClientHandler();
handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

// Test 1: AuthService.API directly
Console.WriteLine("=== Test 1: AuthService.API Direct (https://localhost:7290) ===");
using (var client = new HttpClient(handler))
{
    client.BaseAddress = new Uri("https://localhost:7290");
    client.Timeout = TimeSpan.FromSeconds(10);

    var loginRequest = new { email = "admin@example.com", password = "AdminUser@123" };
    var content = new StringContent(JsonSerializer.Serialize(loginRequest), System.Text.Encoding.UTF8, "application/json");

    try
    {
        var response = await client.PostAsync("/api/Auth/Login", content);
        Console.WriteLine($"✅ Status: {response.StatusCode}");
        var body = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"✅ Response: {body}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
        Console.WriteLine($"❌ InnerException: {ex.InnerException?.Message}");
    }
}

// Test 2: API Gateway
Console.WriteLine("\n=== Test 2: OcelotApiGateway (https://localhost:7095) ===");
using (var client = new HttpClient(handler))
{
    client.BaseAddress = new Uri("https://localhost:7095");
    client.Timeout = TimeSpan.FromSeconds(10);

    var loginRequest = new { email = "admin@example.com", password = "AdminUser@123" };
    var content = new StringContent(JsonSerializer.Serialize(loginRequest), System.Text.Encoding.UTF8, "application/json");

    try
    {
        var response = await client.PostAsync("/auth/Login", content);
        Console.WriteLine($"✅ Status: {response.StatusCode}");
        var body = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"✅ Response: {body}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error: {ex.Message}");
        Console.WriteLine($"❌ InnerException: {ex.InnerException?.Message}");
    }
}

Console.WriteLine("\nDone!");
