using InstaUp.Application.Validator;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Http;

namespace InstaUp.Infrastructure.Services
{
    public sealed class UserServices(Microsoft.AspNetCore.Identity.UserManager<AppUser> userManager, ICurrentUserService currentUserService) : IUserServices
    {
        public int TotalUsersCount => userManager.Users.Count();

        public async Task<bool> AssignRoleDeleteUser(string userId)
        {
            AppUser? user = await userManager.FindByIdAsync(userId) ?? throw new UnauthorizedAccessException("Istifadeci tapilmadi");

            var roles = await userManager.GetRolesAsync(user) ?? throw new NotFoundException("Role tapilmadi");
            var result = await userManager.RemoveFromRolesAsync(user, roles);
            return result.Succeeded;
        }

        public async Task AssignRoleToUserAsync(string userId, string[] Roles)
        {
            AppUser? user = await userManager.FindByIdAsync(userId) ?? throw new UnauthorizedAccessException("Istifadeci tapilmadi");

            var roles = await userManager.GetRolesAsync(user) ?? throw new NotFoundException("Role tapilmadi");
            var result = await userManager.RemoveFromRolesAsync(user, roles);
            if (result.Succeeded)
                await userManager.AddToRolesAsync(user, Roles);


        }

        public async Task<bool> DeleteUser(string userId)
        {
            AppUser? user = await userManager.FindByIdAsync(userId) ?? throw new UnauthorizedAccessException("Istifadeci tapilmadi");
            await userManager.DeleteAsync(user);
            return true;
        }

        public async Task<List<AppUser>> GetAllUsersAsync(int page, int size)
        {
            var user = await userManager.Users.Skip((page - 1) * size).Take(size).ToListAsync();
            return user;
        }

        public async Task<string[]> GetRoleToUserAsync(string userIdOrName)
        {
            AppUser? user = await userManager.FindByIdAsync(userIdOrName) ?? throw new UnauthorizedAccessException("Istifadeci tapilmadi");

            var roles = await userManager.GetRolesAsync(user) ?? throw new NotFoundException("Role tapilmadi");

            return roles.ToArray();
        }

        public async Task UpdatedPassword(string userId, string resetToken, string newPassword)
        {
            AppUser user = await userManager.FindByIdAsync(userId) ?? throw new UnauthorizedAccessException("Istifadeci tapilmadi");
            var result = await userManager.ResetPasswordAsync(user, resetToken, newPassword);
            if (!result.Succeeded)
                throw new BadRequestException("Parol yenilenemedi");

        }

        public async Task<bool> UpdateRefreshToken(string refreshToken, AppUser user, int addOnAccessTokenDate)
        {
            if (user == null) throw new UnauthorizedAccessException("Istifadeci tapilmadi");

            user.RefreshToken = refreshToken;
            user.RefreshExpiredAt = DateTime.UtcNow.ToUniversalTime().AddSeconds(addOnAccessTokenDate);

            var result = await userManager.UpdateAsync(user);

            return result.Succeeded;
        }

        public async Task<AppUser> UserDashboard()
        {
            var userId = currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                throw new UnauthorizedAccessException("Istifadeci tapilmadi");

            AppUser user = await userManager.FindByIdAsync(userId) ?? throw new UnauthorizedAccessException("Istifadeci tapilmadi");
            return user;

        }
    }
}
