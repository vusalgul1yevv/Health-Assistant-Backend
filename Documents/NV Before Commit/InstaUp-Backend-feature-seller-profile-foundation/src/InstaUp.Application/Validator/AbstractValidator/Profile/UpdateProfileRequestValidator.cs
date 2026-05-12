using InstaUp.Contracts.Dto.Profiles;

namespace InstaUp.Application.Validator.AbstractValidator.Profile;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequestDto>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.BusinessName).MaximumLength(100);
        RuleFor(x => x.OwnerName).MaximumLength(100);
        RuleFor(x => x.Phone)
            .MaximumLength(30)
            .Matches(@"^\+?[0-9\s\-()]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}
