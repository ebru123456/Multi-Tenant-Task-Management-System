using MultiTenantTaskManagement.Core.Entities;

namespace MultiTenantTaskManagement.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, string organizationName);
}
