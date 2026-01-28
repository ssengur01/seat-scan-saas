using SeatScan.Core.Interfaces;

namespace SeatScan.Infrastructure.Services;

public class TenantContextService : ITenantContext
{
    private Guid? _tenantId;
    private string? _tenantSlug;

    public Guid? TenantId => _tenantId;
    public string? TenantSlug => _tenantSlug;
    public bool IsAuthenticated => _tenantId.HasValue;

    public void SetTenant(Guid tenantId, string tenantSlug)
    {
        _tenantId = tenantId;
        _tenantSlug = tenantSlug;
    }

    public void Clear()
    {
        _tenantId = null;
        _tenantSlug = null;
    }
}
