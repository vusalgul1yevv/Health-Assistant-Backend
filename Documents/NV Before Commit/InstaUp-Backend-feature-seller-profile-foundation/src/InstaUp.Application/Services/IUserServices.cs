using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Services
{
    public interface IUserServices
    {
        Task<AppUser> UserDashboard();
        Task<bool> UpdateRefreshToken(string refreshToken, AppUser user, int addOnAccessTokenDate);
        Task UpdatedPassword(string userId, string resetToken, string newPassword);
        Task<List<AppUser>> GetAllUsersAsync(int page, int size);

        int TotalUsersCount { get; }
        Task AssignRoleToUserAsync(string userId, string[] Roles);
        Task<string[]> GetRoleToUserAsync(string userIdOrName);
        Task<bool> AssignRoleDeleteUser(string userId);
        Task<bool> DeleteUser(string userId);
        
    }
}
