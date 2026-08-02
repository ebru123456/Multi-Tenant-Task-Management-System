using FluentValidation;
using MultiTenantTaskManagement.Application.DTOs.Auth;

namespace MultiTenantTaskManagement.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.OrganizationName)
            .NotEmpty().WithMessage("Organizasyon adı boş bırakılamaz.")
            .MaximumLength(100).WithMessage("Organizasyon adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.AdminFullName)
            .NotEmpty().WithMessage("Yönetici ad soyad boş bırakılamaz.")
            .MaximumLength(150).WithMessage("Yönetici ad soyad en fazla 150 karakter olabilir.");

        RuleFor(x => x.AdminEmail)
            .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
            .EmailAddress().WithMessage("Geçersiz e-posta adresi formatı.")
            .MaximumLength(150).WithMessage("E-posta adresi en fazla 150 karakter olabilir.");

        RuleFor(x => x.AdminPassword)
            .NotEmpty().WithMessage("Şifre boş bırakılamaz.")
            .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");
    }
}
