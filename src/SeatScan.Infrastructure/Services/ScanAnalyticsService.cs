using SeatScan.Core.Entities;
using SeatScan.Infrastructure.Data;

namespace SeatScan.Infrastructure.Services;

public interface IScanAnalyticsService
{
    Task LogScanAsync(Guid seatId, Guid tenantId, string? userAgent, string? ipAddress, CancellationToken cancellationToken = default);
}

public class ScanAnalyticsService : IScanAnalyticsService
{
    private readonly ApplicationDbContext _context;

    public ScanAnalyticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogScanAsync(Guid seatId, Guid tenantId, string? userAgent, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var scan = new QRCodeScan
        {
            Id = Guid.NewGuid(),
            SeatId = seatId,
            TenantId = tenantId,
            UserAgent = userAgent,
            IpAddress = ipAddress,
            ScannedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _context.QRCodeScans.Add(scan);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
