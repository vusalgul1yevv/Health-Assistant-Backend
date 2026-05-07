using InstaUp.Contracts.Dto.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Application.Services
{
    public interface IRoleServices
    {
        Task<List<AppRole>> GetAllRolesAsync();
         Task<AppRole> GetRoleByIdAsync(string id);
         Task<bool> CreateRoleAsync(CreateRoleDto model);
         Task<bool> UpdateRoleAsync(UpdateRoleDto model);
         Task<bool> DeleteRoleAsync(string id);
    }
}
