using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Contracts.Dto.Verifcation
{
    public sealed record VerifacationCode(
        string UserId,
        string Code,
        DateTime ExpirationTime
        );
    
}
