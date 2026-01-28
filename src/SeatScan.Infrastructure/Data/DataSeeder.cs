using Microsoft.EntityFrameworkCore;
using SeatScan.Core.Entities;
using SeatScan.Core.Enums;
using SeatScan.Core.ValueObjects;
using BCrypt.Net;

namespace SeatScan.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Tenants.AnyAsync())
        {
            return;
        }

        var tenantId = Guid.NewGuid();
        var adminUserId = Guid.NewGuid();
        var venueId = Guid.NewGuid();
        var roomId = Guid.NewGuid();

        var tenant = new Tenant
        {
            Id = tenantId,
            Name = "ACME Corporation",
            Slug = TenantSlug.FromName("ACME Corporation"),
            IsActive = true,
            ContactEmail = "contact@acme.com",
            ContactPhone = "+1234567890",
            Address = "123 Main Street, New York, NY 10001",
            CreatedAt = DateTime.UtcNow
        };

        // Password: Admin123!
        var adminUser = new User
        {
            Id = adminUserId,
            TenantId = tenantId,
            Email = "admin@acme.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FirstName = "Admin",
            LastName = "User",
            Role = UserRole.TenantAdmin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var venue = new Venue
        {
            Id = venueId,
            TenantId = tenantId,
            Name = "Main Office",
            Description = "Headquarters building",
            Address = "456 Office Avenue",
            City = "Demo City",
            Country = "Demo Country",
            PostalCode = "12345",
            Latitude = 40.7128,
            Longitude = -74.0060,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var room = new Room
        {
            Id = roomId,
            TenantId = tenantId,
            VenueId = venueId,
            Name = "Conference Room A",
            Description = "Main conference room with 50 seats",
            Capacity = 50,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var seats = new List<Seat>
        {
            new Seat
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                RoomId = roomId,
                PublicId = PublicId.Generate(),
                Name = "Seat A1",
                QRCodeValue = GenerateQRValue(tenant.Slug, "seat-a1"),
                Coordinates = NormalizedCoordinates.Create(0.1, 0.1, 0.15, 0.1),
                Status = SeatStatus.Active,
                CreatedAt = DateTime.UtcNow
            },
            new Seat
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                RoomId = roomId,
                PublicId = PublicId.Generate(),
                Name = "Seat A2",
                QRCodeValue = GenerateQRValue(tenant.Slug, "seat-a2"),
                Coordinates = NormalizedCoordinates.Create(0.3, 0.1, 0.15, 0.1),
                Status = SeatStatus.Active,
                CreatedAt = DateTime.UtcNow
            },
            new Seat
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                RoomId = roomId,
                PublicId = PublicId.Generate(),
                Name = "Seat A3",
                QRCodeValue = GenerateQRValue(tenant.Slug, "seat-a3"),
                Coordinates = NormalizedCoordinates.Create(0.5, 0.1, 0.15, 0.1),
                Status = SeatStatus.Active,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Tenants.Add(tenant);
        context.Users.Add(adminUser);
        context.Venues.Add(venue);
        context.Rooms.Add(room);
        context.Seats.AddRange(seats);

        await context.SaveChangesAsync();
    }

    private static string GenerateQRValue(TenantSlug tenantSlug, string seatPublicId)
    {
        return $"https://app.local/t/{tenantSlug}/s/{seatPublicId}";
    }
}
