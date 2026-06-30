using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Aggregates.Farms;
using CropRotation.Domain.Aggregates.Optimizations;
using CropRotation.Domain.Aggregates.Users;
using Microsoft.EntityFrameworkCore;

namespace CropRotation.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Farm> Farms => Set<Farm>();
    public DbSet<Crop> Crops => Set<Crop>();
    public DbSet<CropHistoricalData> CropHistoricalData => Set<CropHistoricalData>();
    public DbSet<RotationYieldAdjustment> RotationYieldAdjustments => Set<RotationYieldAdjustment>();
    public DbSet<OptimizationRun> OptimizationRuns => Set<OptimizationRun>();
    public DbSet<OptimizationSolution> OptimizationSolutions => Set<OptimizationSolution>();
    public DbSet<SolutionAllocation> SolutionAllocations => Set<SolutionAllocation>();
    public DbSet<RotationConstraint> RotationConstraints => Set<RotationConstraint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
