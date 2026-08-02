using FluentValidation;
using MultiTenantTaskManagement.Application.DTOs.Auth;

namespace MultiTenantTaskManagement.Application.Validators;

public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Kullanıcı ad soyad boş bırakılamaz.")
            .MaximumLength(150).WithMessage("Kullanıcı ad soyad en fazla 150 karakter olabilir.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
            .EmailAddress().WithMessage("Geçersiz e-posta adresi formatı.")
            .MaximumLength(150).WithMessage("E-posta adresi en fazla 150 karakter olabilir.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre boş bırakılamaz.")
            .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Geçersiz rol seçimi.");
    }
}
