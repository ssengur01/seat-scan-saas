using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.Enums;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Tests.Integration.Services;

public class ScanAnalyticsServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ScanAnalyticsService _scanAnalyticsService;

    public ScanAnalyticsServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantContext = new TenantContextService();
        _context = new ApplicationDbContext(options, tenantContext);
        _scanAnalyticsService = new ScanAnalyticsService(_context);
    }

    [Fact]
    public async Task LogScanAsync_ShouldCreateScanRecord()
    {
        var tenantId = Guid.NewGuid();
        var seatId = Guid.NewGuid();
        var userAgent = "Mozilla/5.0 Test Browser";
        var ipAddress = "192.168.1.1";

        await _scanAnalyticsService.LogScanAsync(seatId, tenantId, userAgent, ipAddress);

        var scan = await _context.QRCodeScans
            .FirstOrDefaultAsync(s => s.SeatId == seatId);

        Assert.NotNull(scan);
        Assert.Equal(seatId, scan.SeatId);
        Assert.Equal(tenantId, scan.TenantId);
        Assert.Equal(userAgent, scan.UserAgent);
        Assert.Equal(ipAddress, scan.IpAddress);
        Assert.True(scan.ScannedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task LogScanAsync_WithNullUserAgent_ShouldCreateScanRecord()
    {
        var tenantId = Guid.NewGuid();
        var seatId = Guid.NewGuid();

        await _scanAnalyticsService.LogScanAsync(seatId, tenantId, null, null);

        var scan = await _context.QRCodeScans
            .FirstOrDefaultAsync(s => s.SeatId == seatId);

        Assert.NotNull(scan);
        Assert.Null(scan.UserAgent);
        Assert.Null(scan.IpAddress);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
