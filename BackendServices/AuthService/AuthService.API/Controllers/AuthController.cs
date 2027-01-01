using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserAppService _userAppService;

        public AuthController(IUserAppService userAppService)
        {
            _userAppService = userAppService;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginDTO loginDTO)
        {
            System.Diagnostics.Debug.WriteLine($"🔍 AuthController.Login - Email: {loginDTO?.Email}");

            if (loginDTO == null)
            {
                System.Diagnostics.Debug.WriteLine("❌ LoginDTO is null!");
                return BadRequest("Invalid request.");
            }

            System.Diagnostics.Debug.WriteLine($"📧 Email: {loginDTO.Email}, Password length: {loginDTO.Password?.Length ?? 0}");

            var user = _userAppService.LoginUser(loginDTO);

            if (user != null)
            {
                System.Diagnostics.Debug.WriteLine($"✅ Login successful for: {user.Email}");
                return Ok(user);
            }

            System.Diagnostics.Debug.WriteLine($"❌ Login failed for: {loginDTO.Email}");
            return BadRequest("Invalid email or password.");
        }

        [HttpPost]
        public IActionResult SignUp([FromBody] SignUpDTO signUpDTO, string role)
        {
            bool isRegistered = _userAppService.SignUpUser(signUpDTO, role);
            if (isRegistered)
            {
                return Ok("User registered successfully.");
            }
            return BadRequest("User registration failed.");
        }

    }   
}
