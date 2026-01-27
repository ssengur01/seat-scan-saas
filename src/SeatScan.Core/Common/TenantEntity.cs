namespace SeatScan.Core.Common;

public abstract class TenantEntity : BaseEntity
{
    public Guid TenantId { get; set; }
}
