using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MultiTenantTaskManagement.Application.Common.Interfaces;
using MultiTenantTaskManagement.Core.Entities;

namespace MultiTenantTaskManagement.Infrastructure.Security;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user, string organizationName)
    {
        var secretKey = _configuration["Jwt:Secret"] ?? "super_secret_key_that_is_at_least_32_characters_long_123456";
        var issuer = _configuration["Jwt:Issuer"] ?? "MultiTenantTaskManagement";
        var audience = _configuration["Jwt:Audience"] ?? "MultiTenantTaskManagementUsers";
        var expiryInMinutes = double.Parse(_configuration["Jwt:ExpiryInMinutes"] ?? "120");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("OrganizationId", user.OrganizationId.ToString()),
            new Claim("OrganizationName", organizationName)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
