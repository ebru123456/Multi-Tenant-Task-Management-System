using Microsoft.EntityFrameworkCore;
using MultiTenantTaskManagement.Core.Entities;
using MultiTenantTaskManagement.Core.Interfaces;
using MultiTenantTaskManagement.Infrastructure.Data;

namespace MultiTenantTaskManagement.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async System.Threading.Tasks.Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        // When checking for email uniqueness during registration, we might not have a TenantId yet.
        // Therefore, we bypass the global query filter to check if the email exists globally.
        return await _context.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);
    }
}
