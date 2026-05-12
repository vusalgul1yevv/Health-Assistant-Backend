using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Authorize;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.Tasks;

namespace InstaUp.Api.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("auth")]
    public sealed class AuthController (IAuthServices authServices, IInstagramOAuthService instagramOAuthService, ICurrentUserService currentUserService): ControllerBase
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

        [HttpPost("instagram/connect/start")]
        [Authorize]
        public async Task<IActionResult> InstagramConnectStart([FromBody] InstagramConnectRequest request)
        {
            var userId = currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            // Security: Use userId from JWT, not from request body
            var connectRequest = new InstagramConnectRequest(request.RequiredPermissions, request.FacebookPageId);
            var redirectResponse = await instagramOAuthService.GenerateConnectUrlAsync(userId, connectRequest);
            return Ok(redirectResponse);
        }

        [HttpGet("instagram/connect/callback")]
        public async Task<IActionResult> InstagramConnectCallback([FromQuery] string? code, [FromQuery] string? state, [FromQuery] string? error, [FromQuery] string? error_description)
        {
            var request = new InstagramConnectCallbackRequest(code, state, error, error_description);
            var result = await instagramOAuthService.HandleConnectCallbackAsync(request);
            return Ok(result);
        }

        [HttpPost("instagram/connect/exchange")]
        public async Task<IActionResult> InstagramConnectExchange([FromBody] InstagramOneTimeCodeExchange exchange)
        {
            var result = await instagramOAuthService.ExchangeOneTimeCodeAsync(exchange);
            return Ok(result);
        }

        [HttpGet("instagram/status")]
        [Authorize]
        public async Task<IActionResult> InstagramStatus()
        {
            var userId = currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var status = await instagramOAuthService.GetInstagramStatusAsync(userId);
            return Ok(status);
        }

        [HttpPost("instagram/disconnect")]
        [Authorize]
        public async Task<IActionResult> InstagramDisconnect()
        {
            var userId = currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var result = await instagramOAuthService.DisconnectInstagramAsync(userId);
            return Ok(new { disconnected = result });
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

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            await authServices.ForgotPasswordAsync(model);
            return Ok(new { message = "Əgər hesab mövcuddursa, reset kod göndərildi." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            await authServices.ResetPasswordAsync(model);
            return Ok(new { message = "Şifrəniz uğurla yeniləndi." });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await authServices.LogoutAsync();
            return Ok(new { message = "Uğurla çıxış edildi." });
        }
    }
}
