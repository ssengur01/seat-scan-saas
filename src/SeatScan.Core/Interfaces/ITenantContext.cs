namespace SeatScan.Core.Interfaces;

public interface ITenantContext
{
    Guid? TenantId { get; }
    string? TenantSlug { get; }
    bool IsAuthenticated { get; }
    void SetTenant(Guid tenantId, string tenantSlug);
    void Clear();
}
