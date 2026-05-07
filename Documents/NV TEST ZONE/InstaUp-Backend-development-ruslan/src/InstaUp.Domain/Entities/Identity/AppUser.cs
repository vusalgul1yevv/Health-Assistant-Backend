

using System.ComponentModel.DataAnnotations.Schema;

namespace InstaUp.Domain.Entities.Identity
{
    public sealed class AppUser:IdentityUser<string>
    {

        public string  FirstName { get; set; } = null!;
        public string LastName { get; set; }= null!;

        public DateTime BrithDate { get; set; }

       

        public string RefreshToken { get; set; } = null;
        public DateTime RefreshExpiredAt { get; set; }   

       

    



    }


    
}
