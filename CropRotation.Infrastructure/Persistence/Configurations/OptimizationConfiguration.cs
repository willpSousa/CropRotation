using CropRotation.Domain.Aggregates.Optimizations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CropRotation.Infrastructure.Persistence.Configurations;

public class OptimizationRunConfiguration : IEntityTypeConfiguration<OptimizationRun>
{
    public void Configure(EntityTypeBuilder<OptimizationRun> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
        builder.Property(r => r.TargetIncome).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(r => r.RiskSteps).IsRequired();
        builder.Property(r => r.Status).IsRequired();
        builder.Property(r => r.ErrorMessage).HasMaxLength(2000);
        builder.Property(r => r.Notes).HasMaxLength(2000);
        builder.Property(r => r.CreatedAt).IsRequired();

        // Store CropIds as JSON array
        builder.Property(r => r.CropIds)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(int.Parse).ToList())
            .HasColumnType("varchar(500)");

        builder.HasOne(r => r.Farm)
            .WithMany()
            .HasForeignKey(r => r.FarmId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Solutions)
            .WithOne()
            .HasForeignKey(s => s.OptimizationRunId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Constraints)
            .WithOne()
            .HasForeignKey(c => c.OptimizationRunId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("OptimizationRuns");
    }
}

public class OptimizationSolutionConfiguration : IEntityTypeConfiguration<OptimizationSolution>
{
    public void Configure(EntityTypeBuilder<OptimizationSolution> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SolutionNumber).IsRequired();
        builder.Property(s => s.TotalIncome).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(s => s.RiskMeasureH).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(s => s.MeanAbsoluteDeviation).HasColumnType("decimal(18,4)").IsRequired();
        builder.Property(s => s.IsEfficientFrontier).IsRequired();

        builder.HasMany(s => s.Allocations)
            .WithOne()
            .HasForeignKey(a => a.OptimizationSolutionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable("OptimizationSolutions");
    }
}

public class SolutionAllocationConfiguration : IEntityTypeConfiguration<SolutionAllocation>
{
    public void Configure(EntityTypeBuilder<SolutionAllocation> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.CropYear1Name).HasMaxLength(200);
        builder.Property(a => a.CropYear2Name).HasMaxLength(200);
        builder.Property(a => a.AreaHa).HasColumnType("decimal(12,4)").IsRequired();
        builder.Property(a => a.NetReturnPerHa).HasColumnType("decimal(14,4)").IsRequired();
        builder.ToTable("SolutionAllocations");
    }
}

public class RotationConstraintConfiguration : IEntityTypeConfiguration<RotationConstraint>
{
    public void Configure(EntityTypeBuilder<RotationConstraint> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Type).IsRequired();
        builder.Property(c => c.Value).HasColumnType("decimal(12,4)");
        builder.Property(c => c.IsActive).IsRequired();
        builder.ToTable("RotationConstraints");
    }
}
