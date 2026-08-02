using FluentValidation;
using MultiTenantTaskManagement.Application.DTOs.Project;

namespace MultiTenantTaskManagement.Application.Validators;

public class CreateProjectDtoValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Proje adı boş bırakılamaz.")
            .MaximumLength(100).WithMessage("Proje adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
    }
}
