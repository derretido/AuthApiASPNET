using Microsoft.AspNetCore.Mvc;
using AuthApi.Services;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            if (request.Username == "admin" && request.Password == "123")
            {
                var token = _authService.GenerateJwtToken(request.Username);
                return Ok(new LoginResponse { Token = token });
            }

            return Unauthorized();
        }
    }
}
