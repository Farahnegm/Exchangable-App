using Exchangable_App.Application.DTOs;
using Exchangable_App.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Exchangable_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
           
            var token = await _authService.UserRegister(dto);
            return Ok(new { Token = token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _authService.UserLogin(dto);
            return Ok(new { Token = token });
        }
    }
}
