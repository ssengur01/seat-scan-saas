using SeatScan.Core.Common;
using SeatScan.Core.Enums;
using SeatScan.Core.ValueObjects;

namespace SeatScan.Core.Entities;

public class Seat : TenantEntity
{
    public Guid RoomId { get; set; }
    public PublicId PublicId { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string QRCodeValue { get; set; } = string.Empty;
    public NormalizedCoordinates? Coordinates { get; set; }
    public SeatStatus Status { get; set; } = SeatStatus.Active;
    public string? MetadataJson { get; set; }

    public Room Room { get; set; } = null!;
    public ICollection<SeatFeature> Features { get; set; } = new List<SeatFeature>();
    public ICollection<QRCodeScan> Scans { get; set; } = new List<QRCodeScan>();
}
