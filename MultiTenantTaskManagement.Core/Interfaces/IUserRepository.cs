using MultiTenantTaskManagement.Core.Entities;

namespace MultiTenantTaskManagement.Core.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    System.Threading.Tasks.Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
