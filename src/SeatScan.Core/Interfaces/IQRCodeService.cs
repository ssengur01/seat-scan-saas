using SeatScan.Core.Entities;

namespace SeatScan.Core.Interfaces;

public interface IQRCodeService
{
    string GenerateQRCodeValue(string tenantSlug, string seatPublicId);
    Task<string> GenerateQRCodeImageAsync(string qrValue, CancellationToken cancellationToken = default);
    Task<Seat?> ResolveQRCodeAsync(string qrValue, CancellationToken cancellationToken = default);
}
