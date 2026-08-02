using MultiTenantTaskManagement.Core.Entities;
using MultiTenantTaskManagement.Core.Interfaces;
using MultiTenantTaskManagement.Infrastructure.Data;

namespace MultiTenantTaskManagement.Infrastructure.Repositories;

public class OrganizationRepository : GenericRepository<Organization>, IOrganizationRepository
{
    public OrganizationRepository(AppDbContext context) : base(context)
    {
    }
}
