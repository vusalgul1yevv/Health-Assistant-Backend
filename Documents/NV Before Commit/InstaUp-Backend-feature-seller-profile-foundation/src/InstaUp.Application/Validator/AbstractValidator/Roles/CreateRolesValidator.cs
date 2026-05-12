

namespace InstaUp.Application.Validator.AbstractValidator.Roles
{
    public sealed class CreateRolesValidator : AbstractValidator<CreateRoleDto>
    {
        public CreateRolesValidator(RoleManager<AppRole> roleManager)
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Rol adı boş ola bilməz.")
                .MaximumLength(100).WithMessage("Rol adı maksimum 100 simvoldan ibarət olmalıdır.")
                .MustAsync(async (name, cancellation) =>
                {
                    return !await roleManager.Roles.AnyAsync(r => r.Name == name);
                })
                .WithMessage("Bu adda rol artıq mövcuddur.");

            RuleFor(x => x.model)
                .IsInEnum().WithMessage("Seçilmiş model düzgün deyil.")
                .Must((dto, model) =>
                {
                    return model.ToString()
                        .Equals(dto.Name, StringComparison.OrdinalIgnoreCase);
                })
                .WithMessage("Rol adı seçilmiş model ilə uyğun olmalıdır.");
        }
    }
}