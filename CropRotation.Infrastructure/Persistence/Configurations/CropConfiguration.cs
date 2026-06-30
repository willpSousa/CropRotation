using CropRotation.Domain.Aggregates.Crops;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CropRotation.Infrastructure.Persistence.Configurations;

public class CropConfiguration : IEntityTypeConfiguration<Crop>
{
    public void Configure(EntityTypeBuilder<Crop> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Code).IsRequired().HasMaxLength(20);
        builder.HasIndex(c => c.Code).IsUnique();
        builder.Property(c => c.Description).HasMaxLength(1000);
        builder.Property(c => c.IsActive).IsRequired();

        builder.HasMany(c => c.HistoricalData)
            .WithOne()
            .HasForeignKey(h => h.CropId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.RotationAdjustments)
            .WithOne()
            .HasForeignKey(r => r.FollowingCropId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("Crops");
    }
}

public class CropHistoricalDataConfiguration : IEntityTypeConfiguration<CropHistoricalData>
{
    public void Configure(EntityTypeBuilder<CropHistoricalData> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Year).IsRequired();
        builder.Property(h => h.Safra).IsRequired().HasMaxLength(20);
        builder.Property(h => h.UF).IsRequired().HasMaxLength(2);
        builder.Property(h => h.YieldKgPerHa).HasColumnType("decimal(12,4)").IsRequired();
        builder.Property(h => h.PricePerKg).HasColumnType("decimal(12,6)").IsRequired();
        builder.Property(h => h.CostPerHa).HasColumnType("decimal(12,4)").IsRequired();

        builder.HasIndex(h => new { h.CropId, h.Year, h.UF }).IsUnique();
        builder.ToTable("CropHistoricalData");
    }
}

public class RotationYieldAdjustmentConfiguration : IEntityTypeConfiguration<RotationYieldAdjustment>
{
    public void Configure(EntityTypeBuilder<RotationYieldAdjustment> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.YieldFactor).HasColumnType("decimal(8,4)").IsRequired();
        builder.ToTable("RotationYieldAdjustments");
    }
}
