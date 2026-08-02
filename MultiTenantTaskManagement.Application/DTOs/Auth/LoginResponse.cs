using MultiTenantTaskManagement.Core.Enums;

namespace MultiTenantTaskManagement.Application.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string OrganizationName { get; set; } = string.Empty;
}
