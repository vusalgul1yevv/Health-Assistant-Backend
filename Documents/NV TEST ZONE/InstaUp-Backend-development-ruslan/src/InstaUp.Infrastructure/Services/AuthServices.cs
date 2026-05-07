

using Google.Apis.Auth;
using InstaUp.Domain.Entities.Enum;
using Microsoft.AspNetCore.Identity;

namespace InstaUp.Infrastructure.Services
{
    public sealed class AuthServices(UserManager<AppUser> userManager, HttpClient _httpClient, IUserServices userServices,ITokenServices tokenServices, IOtpService otpService,
SignInManager<AppUser> _signinManager) : IAuthServices
    {
        public async Task<Token> GoogleLogin(GoogleLoginDto model)
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string> { Configuration.GoogleClientId }

            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(model.IdToken, settings);



            var info = new UserLoginInfo("GOOGLE", payload.Subject, "GOOGLE");
            AppUser? user = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey)
          ?? throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır"); ;
            return tokenServices.CreateAccessToken(900, user);
        }
        public async Task<Token> LoginAsync(LoginDto loginDto)
        {
            AppUser user = await userManager.FindByEmailAsync(loginDto.Email)
                ?? throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır");

            if (!user.EmailConfirmed)
                throw new UnauthorizedAccessException("Email təsdiqlənməyib");

            if (!user.PhoneNumberConfirmed)
                throw new UnauthorizedAccessException("Telefon nömrəsi təsdiqlənməyib");

            var result = await _signinManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır");

 
            var accessToken = tokenServices.CreateAccessToken( 900, user); 
            var refreshToken = tokenServices.GenerateRefreshToken();  
          


           

            
            
            var token = new TokenDto

            {
                AccessToken = accessToken.GetToken.AccessToken,
                RefreshToken = refreshToken,
                ExpireAt = DateTime.UtcNow.AddMinutes(loginDto.accessTokenLifeTimeInMinutes)
            };




            await userServices.UpdateRefreshToken(refreshToken, user, 900);

            return accessToken;


        }

        public async Task<Token> RefreshTokenAsync(string model)
        {
            AppUser? user = userManager.Users.FirstOrDefault(u => u.RefreshToken == model);

            if (user != null && user?.RefreshExpiredAt > DateTime.UtcNow)
            {

                Token token = tokenServices.CreateAccessToken(15, user);

                return token;
            }
            throw new UnauthorizedAccessException("Token yanlışdır");
        }
        public async Task<bool> RegisterAsync(RegisterDto model)
        {
            AppUser user = new()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.Code + model.PhoneNumber,
                BrithDate = model.BrithDate
            };
            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));



            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                var code = otpService.GenerateVerificationCode();


                await otpService.SaveVerificationCodeAsync(user.Id, code);
                await userManager.AddToRoleAsync(user, nameof(RoleModel.User));
               
            }
            return true;
        }
    }
}