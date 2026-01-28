using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.Enums;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Tests.Integration.Services;

public class QRCodeServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly QRCodeService _qrCodeService;

    public QRCodeServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var tenantContext = new TenantContextService();
        _context = new ApplicationDbContext(options, tenantContext);
        _qrCodeService = new QRCodeService(_context);
    }

    [Fact]
    public void GenerateQRCodeValue_ShouldCreateValidUrl()
    {
        var tenantSlug = "test-company";
        var seatPublicId = "abc123";

        var result = _qrCodeService.GenerateQRCodeValue(tenantSlug, seatPublicId);

        Assert.Equal("https://app.local/t/test-company/s/abc123", result);
    }

    [Fact]
    public async Task ResolveQRCodeAsync_WithValidQRCode_ShouldReturnSeat()
    {
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = "Test Company",
            Slug = TenantSlug.Create("test-company"),
            IsActive = true
        };

        var venue = new Venue
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            Name = "Test Venue",
            IsActive = true
        };

        var room = new Room
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            VenueId = venue.Id,
            Name = "Test Room",
            IsActive = true
        };

        var seat = new Seat
        {
            Id = Guid.NewGuid(),
            TenantId = tenant.Id,
            RoomId = room.Id,
            PublicId = PublicId.Create("abc123"),
            Name = "Seat A1",
            QRCodeValue = "https://app.local/t/test-company/s/abc123",
            Status = SeatStatus.Active
        };

        _context.Tenants.Add(tenant);
        _context.Venues.Add(venue);
        _context.Rooms.Add(room);
        _context.Seats.Add(seat);
        await _context.SaveChangesAsync();

        var result = await _qrCodeService.ResolveQRCodeAsync(seat.QRCodeValue);

        Assert.NotNull(result);
        Assert.Equal(seat.Id, result.Id);
        Assert.Equal("Seat A1", result.Name);
        Assert.NotNull(result.Room);
        Assert.Equal("Test Room", result.Room.Name);
    }

    [Fact]
    public async Task ResolveQRCodeAsync_WithInvalidQRCode_ShouldReturnNull()
    {
        var result = await _qrCodeService.ResolveQRCodeAsync("https://invalid.url/qr/123");

        Assert.Null(result);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
