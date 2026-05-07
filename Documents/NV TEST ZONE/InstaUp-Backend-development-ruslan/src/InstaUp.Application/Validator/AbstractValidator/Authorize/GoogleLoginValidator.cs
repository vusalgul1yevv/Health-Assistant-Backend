

namespace InstaUp.Application.Validator.AbstractValidator.Authorize
{
    public sealed class GoogleLoginValidator : AbstractValidator<GoogleLoginDto>
    {
        public GoogleLoginValidator()
        {
            RuleFor(x => x.IdToken)
       .NotEmpty()
       .WithMessage("IdToken boş ola bilməz");

            RuleFor(x => x.AccessTokenLifeTimeInMinutes)
                .GreaterThan(0)
                .WithMessage("AccessTokenLifeTimeInMinutes 0-dan böyük olmalıdır");
        }
    }
}
