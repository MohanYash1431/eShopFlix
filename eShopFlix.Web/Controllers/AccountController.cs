using eShopFlix.Web.HttpClients;
using eShopFlix.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;
using System.Diagnostics;

namespace eShopFlix.Web.Controllers
{
    public class AccountController : Controller
    {
        public readonly AuthServiceClient _authServiceClient;

        public AccountController(AuthServiceClient authServiceClient)
        {
            _authServiceClient = authServiceClient;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }

            try
            {
                var user = await _authServiceClient.LoginAsync(loginModel);
                if (user != null)
                {
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Invalid email or password.");
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.BadRequest)
            {
                ModelState.AddModelError(string.Empty, "The login request was invalid. Check your email and password.");
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
            {
                var errorMsg = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] LOGIN ERROR - {ex.GetType().Name}: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(errorMsg);
                ModelState.AddModelError(string.Empty, "Unable to sign in right now. Please try again later.");
            }
            catch (Exception ex)
            {
                var errorMsg = $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] UNEXPECTED ERROR - {ex.GetType().Name}: {ex.Message}";
                System.Diagnostics.Debug.WriteLine(errorMsg);
                throw;
            }

            return View(loginModel);
        }
    }
}
