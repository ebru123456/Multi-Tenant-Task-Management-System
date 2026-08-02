using MultiTenantTaskManagement.Application.Common.Interfaces;
using MultiTenantTaskManagement.Application.DTOs.Auth;
using MultiTenantTaskManagement.Core.Entities;
using MultiTenantTaskManagement.Core.Enums;
using MultiTenantTaskManagement.Core.Interfaces;

namespace MultiTenantTaskManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly ITenantService _tenantService;

    public AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        ITenantService tenantService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _tenantService = tenantService;
    }

    public async System.Threading.Tasks.Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        // Get user by email (query ignores tenant filter in repository)
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (user == null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Geçersiz e-posta veya şifre.");
        }

        // Load organization details (to get organization name)
        // Since global query filters are enabled for organizations, we bypass it or get by ID
        // In our repository, organizations don't have TenantId filter (it's the top level entity),
        // but let's make sure we query correctly.
        var organization = await _unitOfWork.Organizations.GetByIdAsync(user.OrganizationId, cancellationToken);
        var orgName = organization?.Name ?? "Bilinmeyen Organizasyon";

        var token = _tokenGenerator.GenerateToken(user, orgName);

        return new LoginResponse
        {
            Token = token,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            OrganizationName = orgName
        };
    }

    public async System.Threading.Tasks.Task<LoginResponse> RegisterOrganizationAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        // Check if email already registered globally
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.AdminEmail, cancellationToken);
        if (existingUser != null)
        {
            throw new ArgumentException("Bu e-posta adresi zaten kullanımda.");
        }

        // Create new organization
        var organization = new Organization
        {
            Id = Guid.NewGuid(),
            Name = request.OrganizationName,
            SubscriptionType = SubscriptionType.Free,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Organizations.AddAsync(organization, cancellationToken);

        // Create Admin user for this organization
        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.AdminFullName,
            Email = request.AdminEmail,
            PasswordHash = _passwordHasher.HashPassword(request.AdminPassword),
            Role = UserRole.Admin,
            OrganizationId = organization.Id
        };

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _tokenGenerator.GenerateToken(user, organization.Name);

        return new LoginResponse
        {
            Token = token,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            OrganizationName = organization.Name
        };
    }

    public async System.Threading.Tasks.Task<UserDto> RegisterUserAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantService.TenantId;
        if (!tenantId.HasValue)
        {
            throw new UnauthorizedAccessException("Organizasyon bilgisi bulunamadı. Lütfen giriş yapın.");
        }

        // Check if email already registered globally
        var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (existingUser != null)
        {
            throw new ArgumentException("Bu e-posta adresi zaten kullanımda.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Role = request.Role,
            OrganizationId = tenantId.Value
        };

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            OrganizationId = user.OrganizationId
        };
    }
}
