using MultiTenantTaskManagement.Core.Interfaces;
using MultiTenantTaskManagement.Infrastructure.Data;

namespace MultiTenantTaskManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private bool _disposed;

    public IUserRepository Users { get; }
    public IProjectRepository Projects { get; }
    public ITaskRepository Tasks { get; }
    public IOrganizationRepository Organizations { get; }

    public UnitOfWork(
        AppDbContext context,
        IUserRepository users,
        IProjectRepository projects,
        ITaskRepository tasks,
        IOrganizationRepository organizations)
    {
        _context = context;
        Users = users;
        Projects = projects;
        Tasks = tasks;
        Organizations = organizations;
    }

    public async System.Threading.Tasks.Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
