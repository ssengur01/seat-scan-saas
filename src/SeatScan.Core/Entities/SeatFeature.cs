using SeatScan.Core.Common;

namespace SeatScan.Core.Entities;

public class SeatFeature : TenantEntity
{
    public Guid SeatId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Value { get; set; }
    public string? IconUrl { get; set; }

    public Seat Seat { get; set; } = null!;
}
