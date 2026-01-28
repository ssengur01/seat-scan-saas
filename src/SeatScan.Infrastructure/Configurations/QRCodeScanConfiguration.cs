using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatScan.Core.Entities;

namespace SeatScan.Infrastructure.Configurations;

public class QRCodeScanConfiguration : IEntityTypeConfiguration<QRCodeScan>
{
    public void Configure(EntityTypeBuilder<QRCodeScan> builder)
    {
        builder.ToTable("QRCodeScans");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.UserAgent)
            .HasMaxLength(500);

        builder.Property(s => s.IpAddress)
            .HasMaxLength(50);

        builder.Property(s => s.Country)
            .HasMaxLength(100);

        builder.Property(s => s.City)
            .HasMaxLength(100);

        builder.Property(s => s.ScannedAt)
            .IsRequired();

        builder.Property(s => s.SeatId)
            .IsRequired();

        builder.Property(s => s.TenantId)
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.HasIndex(s => s.ScannedAt);
        builder.HasIndex(s => new { s.SeatId, s.ScannedAt });
    }
}
