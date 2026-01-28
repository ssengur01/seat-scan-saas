using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatScan.Core.Entities;
using SeatScan.Core.ValueObjects;
using System.Text.Json;

namespace SeatScan.Infrastructure.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("Seats");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.PublicId)
            .IsRequired()
            .HasMaxLength(50)
            .HasConversion(
                publicId => publicId.Value,
                value => PublicId.Create(value));

        builder.HasIndex(s => s.PublicId)
            .IsUnique();

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.QRCodeValue)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(s => s.QRCodeValue)
            .IsUnique();

        builder.Property(s => s.Coordinates)
            .HasConversion(
                coords => coords == null ? null : JsonSerializer.Serialize(new
                {
                    coords.X,
                    coords.Y,
                    coords.Width,
                    coords.Height
                }, (JsonSerializerOptions?)null),
                json => json == null ? null : DeserializeCoordinates(json))
            .HasMaxLength(200);

        builder.Property(s => s.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(s => s.MetadataJson)
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.RoomId)
            .IsRequired();

        builder.Property(s => s.TenantId)
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.HasMany(s => s.Features)
            .WithOne(f => f.Seat)
            .HasForeignKey(f => f.SeatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(s => s.Scans)
            .WithOne(sc => sc.Seat)
            .HasForeignKey(sc => sc.SeatId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static NormalizedCoordinates? DeserializeCoordinates(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        var data = JsonSerializer.Deserialize<CoordinatesData>(json);
        if (data == null)
            return null;

        return NormalizedCoordinates.Create(data.X, data.Y, data.Width, data.Height);
    }

    private class CoordinatesData
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }
}
