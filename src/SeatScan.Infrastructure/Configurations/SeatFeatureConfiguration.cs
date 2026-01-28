using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeatScan.Core.Entities;

namespace SeatScan.Infrastructure.Configurations;

public class SeatFeatureConfiguration : IEntityTypeConfiguration<SeatFeature>
{
    public void Configure(EntityTypeBuilder<SeatFeature> builder)
    {
        builder.ToTable("SeatFeatures");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(f => f.Value)
            .HasMaxLength(500);

        builder.Property(f => f.IconUrl)
            .HasMaxLength(500);

        builder.Property(f => f.SeatId)
            .IsRequired();

        builder.Property(f => f.TenantId)
            .IsRequired();

        builder.Property(f => f.CreatedAt)
            .IsRequired();
    }
}
