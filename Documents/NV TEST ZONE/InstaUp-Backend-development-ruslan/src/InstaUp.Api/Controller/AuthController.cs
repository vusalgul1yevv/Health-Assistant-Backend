using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Authorize;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InstaUp.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController (IAuthServices authServices): ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var token = await authServices.LoginAsync(loginDto);
            return Ok(token);
        }
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto model)
        {
            var token = await authServices.GoogleLogin(model);
            return Ok(token);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] string model)
        {
            var token = await authServices.RefreshTokenAsync(model);
            return Ok(token);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var result = await authServices.RegisterAsync(model);
            return Ok(result);
        }
    }
}
