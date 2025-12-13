using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Application.DTOs;
using RealEstate.Application.Services;
using Application.Common.Models;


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

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var user = await _authService.Register(dto);

            if (user == null)
                return BadRequest(ApiResponse<string>.FailResponse("User already exists."));

            var data = new { user.Id, user.UserName, user.Email };
            return Ok(ApiResponse<object>.SuccessResponse(data, "User registered successfully."));
        }

        // LOGIN
        [HttpPost("login")]
        public IActionResult Login(UserLoginDto dto)
        {
            var token = _authService.Login(dto);

            if (token == null)
                return Unauthorized(ApiResponse<string>.FailResponse("Wrong email or password."));

                return Ok(ApiResponse<object>.SuccessResponse(
                 new { Token = token },
                 "User logged in successfully."));
        }
    }
}
