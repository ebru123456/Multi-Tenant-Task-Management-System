namespace MultiTenantTaskManagement.Application.DTOs.Auth;

public class RegisterRequest
{
    public string OrganizationName { get; set; } = string.Empty;
    public string AdminFullName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
}
