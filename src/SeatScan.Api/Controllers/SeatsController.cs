using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeatScan.Core.DTOs;
using SeatScan.Core.Interfaces;
using SeatScan.Infrastructure.Data;
using SeatScan.Infrastructure.Services;

namespace SeatScan.Api.Controllers;

[ApiController]
[Route("api/t/{tenantSlug}/[controller]")]
public class SeatsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IQRCodeService _qrCodeService;
    private readonly IScanAnalyticsService _scanAnalyticsService;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<SeatsController> _logger;

    public SeatsController(
        ApplicationDbContext context,
        IQRCodeService qrCodeService,
        IScanAnalyticsService scanAnalyticsService,
        ITenantContext tenantContext,
        ILogger<SeatsController> logger)
    {
        _context = context;
        _qrCodeService = qrCodeService;
        _scanAnalyticsService = scanAnalyticsService;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    [HttpGet("{publicId}")]
    public async Task<ActionResult<SeatDetailResponse>> GetSeat(string tenantSlug, string publicId)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Slug.Value == tenantSlug);

        if (tenant == null)
        {
            return NotFound(new { message = "Tenant not found" });
        }

        _tenantContext.SetTenant(tenant.Id, tenantSlug);

        var seat = await _context.Seats
            .Include(s => s.Room)
                .ThenInclude(r => r.Venue)
            .Include(s => s.Features)
            .FirstOrDefaultAsync(s => s.PublicId.Value == publicId);

        if (seat == null)
        {
            return NotFound(new { message = "Seat not found" });
        }

        var userAgent = Request.Headers.UserAgent.ToString();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        await _scanAnalyticsService.LogScanAsync(seat.Id, tenant.Id, userAgent, ipAddress);

        var response = new SeatDetailResponse
        {
            PublicId = seat.PublicId.Value,
            Name = seat.Name,
            Status = seat.Status.ToString(),
            Coordinates = seat.Coordinates != null ? new CoordinatesDto
            {
                X = seat.Coordinates.X,
                Y = seat.Coordinates.Y,
                Width = seat.Coordinates.Width,
                Height = seat.Coordinates.Height
            } : null,
            RoomName = seat.Room.Name,
            VenueName = seat.Room.Venue.Name,
            Features = seat.Features.Select(f => new SeatFeatureDto
            {
                Name = f.Name,
                Value = f.Value,
                IconUrl = f.IconUrl
            }).ToList(),
            MetadataJson = seat.MetadataJson
        };

        _logger.LogInformation("Seat scanned: {SeatId} by {IpAddress}", seat.Id, ipAddress);

        return Ok(response);
    }

    [HttpGet("qr/{qrValue}")]
    public async Task<ActionResult<SeatDetailResponse>> ResolveSeat(string tenantSlug, string qrValue)
    {
        var decodedQrValue = Uri.UnescapeDataString(qrValue);

        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Slug.Value == tenantSlug);

        if (tenant == null)
        {
            return NotFound(new { message = "Tenant not found" });
        }

        _tenantContext.SetTenant(tenant.Id, tenantSlug);

        var seat = await _qrCodeService.ResolveQRCodeAsync(decodedQrValue);

        if (seat == null)
        {
            return NotFound(new { message = "QR code not found" });
        }

        var userAgent = Request.Headers.UserAgent.ToString();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        await _scanAnalyticsService.LogScanAsync(seat.Id, tenant.Id, userAgent, ipAddress);

        var response = new SeatDetailResponse
        {
            PublicId = seat.PublicId.Value,
            Name = seat.Name,
            Status = seat.Status.ToString(),
            Coordinates = seat.Coordinates != null ? new CoordinatesDto
            {
                X = seat.Coordinates.X,
                Y = seat.Coordinates.Y,
                Width = seat.Coordinates.Width,
                Height = seat.Coordinates.Height
            } : null,
            RoomName = seat.Room.Name,
            VenueName = seat.Room.Venue.Name,
            Features = seat.Features.Select(f => new SeatFeatureDto
            {
                Name = f.Name,
                Value = f.Value,
                IconUrl = f.IconUrl
            }).ToList(),
            MetadataJson = seat.MetadataJson
        };

        _logger.LogInformation("QR code resolved: {QRValue} to Seat {SeatId}", decodedQrValue, seat.Id);

        return Ok(response);
    }
}
