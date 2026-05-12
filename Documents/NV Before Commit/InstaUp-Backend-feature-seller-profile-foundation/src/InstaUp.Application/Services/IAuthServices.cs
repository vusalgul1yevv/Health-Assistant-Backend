using InstaUp.Contracts.Dto.Authorize;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Services
{
    public interface IAuthServices
    {
        Task<Token> LoginAsync(LoginDto loginDto);
        Task<bool> RegisterAsync(RegisterDto model);
        Task<Token> RefreshTokenAsync(string model);
        Task<Token> GoogleLogin(GoogleLoginDto model);
        Task ForgotPasswordAsync(ForgotPasswordDto model);
        Task ResetPasswordAsync(ResetPasswordDto model);
        Task LogoutAsync();
    }
}
