using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.Interfaces;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;

namespace SeatScan.Infrastructure.Services;

public class QRCodeService : IQRCodeService
{
    private readonly ApplicationDbContext _context;
    private const string BaseUrl = "https://app.local";

    public QRCodeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public string GenerateQRCodeValue(string tenantSlug, string seatPublicId)
    {
        return $"{BaseUrl}/t/{tenantSlug}/s/{seatPublicId}";
    }

    public Task<string> GenerateQRCodeImageAsync(string qrValue, CancellationToken cancellationToken = default)
    {
        return Task.FromResult($"data:image/svg+xml,<svg>QR:{qrValue}</svg>");
    }

    public async Task<Seat?> ResolveQRCodeAsync(string qrValue, CancellationToken cancellationToken = default)
    {
        var seat = await _context.Seats
            .Include(s => s.Room)
                .ThenInclude(r => r.Venue)
            .Include(s => s.Features)
            .FirstOrDefaultAsync(s => s.QRCodeValue == qrValue, cancellationToken);

        return seat;
    }
}
