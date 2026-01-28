using SeatScan.Core.Entities;

namespace SeatScan.Core.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user, Tenant tenant);
    bool ValidateToken(string token);
}
