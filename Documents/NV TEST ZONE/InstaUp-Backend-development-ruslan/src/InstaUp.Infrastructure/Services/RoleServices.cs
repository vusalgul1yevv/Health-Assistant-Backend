using InstaUp.Application.Validator;
using InstaUp.Contracts.Dto.Roles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Infrastructure.Services
{
    public sealed class RoleServices(RoleManager<AppRole> roleManager) : IRoleServices
    {
        public async Task<bool> CreateRoleAsync(CreateRoleDto model)
        {
          var role = new AppRole
          {
              Name = model.Name,
              ConcurrencyStamp=model.Name.ToUpper(),
              RoleModel=model.model
          };
            await roleManager.CreateAsync(role);
            return true;
        }

        public async Task<bool> DeleteRoleAsync(string id)
        {
           var roles = await roleManager.FindByIdAsync(id);
            if (roles == null)
                throw new Exception("Role tapılmadı");
            await roleManager.DeleteAsync(roles);
            return true;
        }

        public async Task<List<AppRole>> GetAllRolesAsync()
        {
            var role = await roleManager.Roles.ToListAsync();   
            return role;    
        }

        public Task<AppRole> GetRoleByIdAsync(string id)
        {
          var role =  roleManager.FindByIdAsync(id) ?? throw new NotFoundException("Role tapılmadı"); ;
            
            return role;
        }

        public async Task<bool> UpdateRoleAsync(UpdateRoleDto model)
        {
            var role = await roleManager.FindByIdAsync(model.Id) ?? throw new NotFoundException("Role tapılmadı"); ;

            role.Name = model.Name;
            role.RoleModel = model.model;
            role.ConcurrencyStamp = model.Name.ToUpper();

            await roleManager.UpdateAsync(role);
            return true;

        }
    }
}
