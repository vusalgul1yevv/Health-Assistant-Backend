using InstaUp.Domain.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Contracts.Dto.Error
{
    public record ErrorResponse(ErrorStatus status, string Title, string Detail);
    

  
}
