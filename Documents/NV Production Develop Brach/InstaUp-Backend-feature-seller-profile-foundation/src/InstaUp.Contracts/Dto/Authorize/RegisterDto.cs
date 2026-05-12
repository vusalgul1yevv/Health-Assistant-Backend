using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Contracts.Dto.Authorize
{
    public record RegisterDto(
        string FirstName,
        string LastName,
        string Email,
        string PhoneNumber,
        string Code,
        string Password,
        string ConfirmPassword,
        bool TermsAccepted,
        DateTime BrithDate
    );
}