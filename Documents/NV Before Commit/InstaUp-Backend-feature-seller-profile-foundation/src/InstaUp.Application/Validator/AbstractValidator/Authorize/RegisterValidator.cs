

using InstaUp.Application.Repository;
using InstaUp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Data.Entity;
using System.Diagnostics.Metrics;

namespace InstaUp.Application.Validator.AbstractValidator.Authorize;

public sealed class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator(UserManager<AppUser> _userManager )
    {
        RuleFor(x => x.FirstName).NotEmpty()
         .WithMessage("Ad sahəsi boş ola bilməz");
            RuleFor(x => x.LastName).NotEmpty()
            .WithMessage("Soyad sahəsi boş ola bilməz");


        RuleFor(x => x.Email)
      .NotEmpty().WithMessage("Email sahəsi boş ola bilməz")
      .EmailAddress().WithMessage("Zəhmət olmasa düzgün email ünvanı daxil edin")
      .MustAsync(async (email, cancellation) =>
          !await _userManager.Users.AnyAsync(a => a.Email == email))
      .WithMessage("Bu email artıq istifadə olunub");

        RuleFor(x => x.BrithDate)
      .Must(date => date <= DateTime.Now.Date)
      .WithMessage("Doğum tarixi bu gündən böyük ola bilməz");

        RuleFor(x => x.PhoneNumber)
    .NotEmpty().WithMessage("Telefon nömrəsi boş ola bilməz")
    .Matches(@"^(50|51|55|70|77|99)\d{7}$")
    .WithMessage("Telefon nömrəsi düzgün formatda deyil (məs: 501234567)");

        RuleFor(x => x.Password)
       .NotEmpty().WithMessage("Şifrə sahəsi boş ola bilməz")
       .MinimumLength(8).WithMessage("Şifrə ən azı 8 simvoldan ibarət olmalıdır")
       .Matches("[A-Z]").WithMessage("Şifrə ən azı bir böyük hərf (A-Z) ehtiva etməlidir")
       .Matches("[a-z]").WithMessage("Şifrə ən azı bir kiçik hərf (a-z) ehtiva etməlidir")
       .Matches("[0-9]").WithMessage("Şifrə ən azı bir rəqəm (0-9) ehtiva etməlidir")
       .Matches("[^a-zA-Z0-9]").WithMessage("Şifrə ən azı bir xüsusi simvol ehtiva etməlidir");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Şifrə təsdiqi ilə şifrə eyni olmalıdır");

        RuleFor(x => x.TermsAccepted)
            .Equal(true).WithMessage("İstifadəçi şərtləri qəbul edilməlidir");

        RuleFor(x => x.Code)
     .NotEmpty().WithMessage("Kod sahəsi boş ola bilməz")
     .Must(code => code.StartsWith("+994"))
     .WithMessage("Kod yalnız +994 ilə başlamalıdır");
    }
}
