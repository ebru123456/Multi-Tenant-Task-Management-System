using MultiTenantTaskManagement.Application.DTOs.Auth;

namespace MultiTenantTaskManagement.Application.Services;

public interface IAuthService
{
    System.Threading.Tasks.Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<LoginResponse> RegisterOrganizationAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<UserDto> RegisterUserAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
}
