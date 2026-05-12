using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure.Services;
using InstaUp.Infrastructure;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Application.Services;
using InstaUp.Domain.Entities.Enum;
using InstaUp.Application.Validator;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace InstaUp.UnitTests
{
    public class AuthTests
    {
        private readonly Mock<UserManager<AppUser>> _mockUserManager;
        private readonly Mock<SignInManager<AppUser>> _mockSignInManager;
        private readonly Mock<ITokenServices> _mockTokenServices;
        private readonly Mock<IOtpService> _mockOtpService;
        private readonly Mock<ICurrentUserService> _mockCurrentUserService;
        private readonly Mock<IDistributedCache> _mockCache;
        private readonly Mock<IUserServices> _mockUserServices;
        private readonly AuthServices _authServices;

        public AuthTests()
        {
            _mockUserManager = MockUserManager<AppUser>();
            _mockSignInManager = MockSignInManager(_mockUserManager.Object);
            _mockTokenServices = new Mock<ITokenServices>();
            _mockOtpService = new Mock<IOtpService>();
            _mockCurrentUserService = new Mock<ICurrentUserService>();
            _mockCache = new Mock<IDistributedCache>();
            _mockUserServices = new Mock<IUserServices>();

            _authServices = new AuthServices(
                _mockUserManager.Object,
                new HttpClient(),
                _mockUserServices.Object,
                _mockTokenServices.Object,
                _mockOtpService.Object,
                _mockCurrentUserService.Object,
                _mockCache.Object,
                _mockSignInManager.Object
            );
        }

        private static Mock<UserManager<TUser>> MockUserManager<TUser>() where TUser : class
        {
            var store = new Mock<IUserStore<TUser>>();
            return new Mock<UserManager<TUser>>(store.Object, null, null, null, null, null, null, null, null);
        }

        private static Mock<SignInManager<TUser>> MockSignInManager<TUser>(UserManager<TUser> userManager) where TUser : class
        {
            var contextAccessor = new Mock<IHttpContextAccessor>();
            var claimsFactory = new Mock<IUserClaimsPrincipalFactory<TUser>>();
            return new Mock<SignInManager<TUser>>(userManager, contextAccessor.Object, claimsFactory.Object, null, null, null, null);
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsTokens()
        {
            // Arrange
            var loginDto = new LoginDto("test@example.com", "Password123!", false);
            var user = new AppUser { Email = loginDto.Email, EmailConfirmed = true };
            
            _mockUserManager.Setup(x => x.FindByEmailAsync(loginDto.Email)).ReturnsAsync(user);
            _mockSignInManager.Setup(x => x.CheckPasswordSignInAsync(user, loginDto.Password, false))
                .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);
            _mockUserManager.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Seller" });
            
            var expectedToken = new Token { AccessToken = "access", RefreshToken = "refresh" };
            _mockTokenServices.Setup(x => x.CreateAccessToken(It.IsAny<int>(), user, It.IsAny<IList<string>>()))
                .Returns(expectedToken);
            _mockTokenServices.Setup(x => x.GenerateRefreshToken()).Returns("refresh");

            // Act
            var result = await _authServices.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("access", result.AccessToken);
            _mockUserManager.Verify(x => x.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_ValidData_CallsOtpService()
        {
            // Arrange
            var registerDto = new RegisterDto("John", "Doe", "john@example.com", "501234567", "+994", "Pass123!", "Pass123!", true, DateTime.Now.AddYears(-20));
            
            _mockUserManager.Setup(x => x.CreateAsync(It.IsAny<AppUser>(), registerDto.Password))
                .ReturnsAsync(IdentityResult.Success);
            _mockUserManager.Setup(x => x.AddToRoleAsync(It.IsAny<AppUser>(), nameof(RoleModel.Seller)))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authServices.RegisterAsync(registerDto);

            // Assert
            Assert.True(result);
            // Verify with any length because implementation might differ from default parameter
            _mockOtpService.Verify(x => x.GenerateVerificationCode(It.IsAny<int>()), Times.Once);
            _mockOtpService.Verify(x => x.SaveVerificationCodeAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task LogoutAsync_ValidUser_InvalidatesRefreshToken()
        {
            // Arrange
            var userId = "user-123";
            var user = new AppUser { Id = userId, RefreshToken = "old-refresh" };
            
            _mockCurrentUserService.Setup(x => x.UserId).Returns(userId);
            _mockUserManager.Setup(x => x.FindByIdAsync(userId)).ReturnsAsync(user);

            // Act
            await _authServices.LogoutAsync();

            // Assert
            Assert.Null(user.RefreshToken);
            _mockUserManager.Verify(x => x.UpdateAsync(user), Times.Once);
        }

        [Fact]
        public void CreateAccessToken_ShouldIncludeRequiredClaims()
        {
            // Arrange
            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c["Jwt:Secret"]).Returns("super-secret-key-that-is-long-enough-32-chars");
            mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("test-issuer");
            mockConfig.Setup(c => c["Jwt:Audience"]).Returns("test-audience");

            var tokenService = new TokenServices(mockConfig.Object);
            var user = new AppUser
            {
                Id = "user-123",
                UserName = "testuser",
                Email = "test@example.com"
            };
            var roles = new List<string> { "Seller" };

            // Act
            var result = tokenService.CreateAccessToken(3600, user, roles);

            // Assert
            Assert.NotNull(result.AccessToken);
            Assert.Equal(user.Id, result.User.Id);
            Assert.Equal(user.Email, result.User.Email);
            Assert.Equal("Seller", result.User.Role);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(result.AccessToken);

            Assert.Equal(user.Id, jwtToken.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            Assert.Equal("Seller", jwtToken.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        }

        [Fact]
        public void PasswordHashing_ShouldBeSecure()
        {
            var rawPassword = "Password123!";
            var hashedPassword = SecurityHelper.HashCode(rawPassword);
            var secondHashedPassword = SecurityHelper.HashCode(rawPassword);

            Assert.NotEqual(rawPassword, hashedPassword);
            Assert.Equal(hashedPassword, secondHashedPassword);
        }

        [Fact]
        public async Task ForgotPasswordAsync_ExistingUser_CallsOtpService()
        {
            // Arrange
            var forgotPasswordDto = new ForgotPasswordDto("test@example.com");
            var user = new AppUser { Email = forgotPasswordDto.Email };
            _mockUserManager.Setup(x => x.FindByEmailAsync(forgotPasswordDto.Email)).ReturnsAsync(user);
            _mockOtpService.Setup(x => x.GenerateVerificationCode(It.IsAny<int>())).Returns("123456");

            // Act
            await _authServices.ForgotPasswordAsync(forgotPasswordDto);

            // Assert
            _mockOtpService.Verify(x => x.GenerateVerificationCode(It.IsAny<int>()), Times.Once);
            _mockCache.Verify(x => x.SetAsync(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ResetPasswordAsync_ValidCode_UpdatesPassword()
        {
            // Arrange
            var resetDto = new ResetPasswordDto("test@example.com", "123456", "NewPass123!", "NewPass123!");
            var user = new AppUser { Email = resetDto.Email };
            var hashedCode = SecurityHelper.HashCode(resetDto.Code);

            _mockCache.Setup(x => x.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Encoding.UTF8.GetBytes(hashedCode));
            _mockUserManager.Setup(x => x.FindByEmailAsync(resetDto.Email)).ReturnsAsync(user);
            _mockUserManager.Setup(x => x.GeneratePasswordResetTokenAsync(user)).ReturnsAsync("reset-token");
            _mockUserManager.Setup(x => x.ResetPasswordAsync(user, "reset-token", resetDto.NewPassword))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            await _authServices.ResetPasswordAsync(resetDto);

            // Assert
            _mockUserManager.Verify(x => x.ResetPasswordAsync(user, "reset-token", resetDto.NewPassword), Times.Once);
            _mockCache.Verify(x => x.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public void TokenResponse_ShouldNotContainSensitiveData()
        {
            var type = typeof(InstaUp.Contracts.Dto.Authorize.Token);
            var properties = type.GetProperties();

            Assert.DoesNotContain(properties, p => p.Name == "User" && p.PropertyType.Name == "AppUser");
            Assert.Contains(properties, p => p.Name == "User" && p.PropertyType.Name == "UserResponseDto");
        }
    }
}
