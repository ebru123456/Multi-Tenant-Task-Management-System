namespace MultiTenantTaskManagement.Application.Common.Interfaces;

public interface ITenantService
{
    Guid? TenantId { get; }
    Guid? UserId { get; }
}
