using SeatScan.Core.Contexts;

namespace SeatScan.Core.Skills;

public class TenantContextResolutionInput
{
    public string? TenantSlug { get; set; }
    public Guid? TenantId { get; set; }
}

public class TenantContextResolutionOutput
{
    public bool Success { get; set; }
    public TenantContext? TenantContext { get; set; }
    public string? ErrorMessage { get; set; }
}

public interface ITenantContextResolutionSkill : ISkill<TenantContextResolutionInput, TenantContextResolutionOutput>
{
}
