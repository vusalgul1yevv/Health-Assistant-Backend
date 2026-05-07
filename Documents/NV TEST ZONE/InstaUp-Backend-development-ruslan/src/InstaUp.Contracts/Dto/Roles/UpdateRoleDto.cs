using InstaUp.Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Contracts.Dto.Roles
{
    public sealed record UpdateRoleDto(
        string Id,  
        string Name,
        RoleModel model
        );
   
}
