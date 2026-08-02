using MultiTenantTaskManagement.Core.Entities;
using MultiTenantTaskManagement.Core.Interfaces;
using MultiTenantTaskManagement.Infrastructure.Data;

namespace MultiTenantTaskManagement.Infrastructure.Repositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context)
    {
    }
}
