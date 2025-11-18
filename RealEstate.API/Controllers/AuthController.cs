using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Services;

namespace RealEstate.API.Controllers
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

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var user = await _authService.Register(dto);
            return Ok(new { user.Id, user.UserName, user.Email });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public IActionResult Login(UserLoginDto dto)
        {
            var token = _authService.Login(dto);
            if (token == null)
                return Unauthorized("Kullanıcı adı veya şifre yanlış");

            return Ok(new { Token = token });
        }
    }
}
