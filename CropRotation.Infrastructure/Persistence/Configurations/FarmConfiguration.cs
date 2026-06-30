using CropRotation.Domain.Aggregates.Farms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CropRotation.Infrastructure.Persistence.Configurations;

public class FarmConfiguration : IEntityTypeConfiguration<Farm>
{
    public void Configure(EntityTypeBuilder<Farm> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.UserId).IsRequired();
        builder.Property(f => f.Name).IsRequired().HasMaxLength(200);
        builder.Property(f => f.TotalAreaHa).HasColumnType("decimal(12,4)").IsRequired();
        builder.Property(f => f.UF).IsRequired().HasMaxLength(2);
        builder.Property(f => f.Location).HasMaxLength(500);
        builder.Property(f => f.CreatedAt).IsRequired();

        builder.ToTable("Farms");
    }
}
