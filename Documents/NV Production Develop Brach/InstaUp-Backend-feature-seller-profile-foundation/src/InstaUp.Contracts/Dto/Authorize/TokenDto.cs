using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Contracts.Dto.Authorize
{
    public sealed class TokenDto
    {
        public string RefreshToken { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
        public DateTime ExpireAt { get; set; }
    }
}
