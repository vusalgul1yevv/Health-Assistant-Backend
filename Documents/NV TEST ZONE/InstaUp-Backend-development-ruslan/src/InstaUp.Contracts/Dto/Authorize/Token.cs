using InstaUp.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Contracts.Dto.Authorize
{
    public sealed class Token
    {

     
        public TokenDto GetToken { get; set; }
        public AppUser User { get; set; }   


    }

}
