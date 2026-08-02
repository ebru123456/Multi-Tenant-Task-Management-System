using MultiTenantTaskManagement.Core.Enums;

namespace MultiTenantTaskManagement.Application.DTOs.Auth;

public class RegisterUserRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
