using FluentValidation;
using MultiTenantTaskManagement.Application.DTOs.Tasks;

namespace MultiTenantTaskManagement.Application.Validators;

public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Görev başlığı boş bırakılamaz.")
            .MaximumLength(150).WithMessage("Görev başlığı en fazla 150 karakter olabilir.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Açıklama en fazla 1000 karakter olabilir.");

        RuleFor(x => x.Priority)
            .IsInEnum().WithMessage("Geçersiz öncelik seviyesi.");

        RuleFor(x => x.ProjectId)
            .NotEmpty().WithMessage("Proje ID boş bırakılamaz.");
            
        RuleFor(x => x.DueDate)
            .Must(date => !date.HasValue || date.Value > DateTime.UtcNow)
            .WithMessage("Bitiş tarihi gelecekte bir zaman olmalıdır.");
    }
}
