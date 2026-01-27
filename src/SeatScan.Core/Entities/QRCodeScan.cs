using SeatScan.Core.Common;

namespace SeatScan.Core.Entities;

public class QRCodeScan : TenantEntity
{
    public Guid SeatId { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public DateTime ScannedAt { get; set; }

    public Seat Seat { get; set; } = null!;
}
