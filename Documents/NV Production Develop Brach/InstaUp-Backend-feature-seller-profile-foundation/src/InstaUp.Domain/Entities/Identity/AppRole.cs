

namespace InstaUp.Domain.Entities.Identity
{
    public sealed class AppRole:IdentityRole<string>    
    {
        public RoleModel RoleModel { get; set; }    
    }
}
