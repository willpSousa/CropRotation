using CropRotation.Domain.Aggregates.Optimizations;
using CropRotation.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CropRotation.Infrastructure.Persistence.Repositories;

public class OptimizationRunRepository(AppDbContext context) : IOptimizationRunRepository
{
    public Task<OptimizationRun?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.OptimizationRuns
            .Include(r => r.Farm)
            .Include(r => r.Constraints)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<OptimizationRun?> GetByIdWithSolutionsAsync(int id, CancellationToken ct = default) =>
        context.OptimizationRuns
            .Include(r => r.Farm)
            .Include(r => r.Constraints)
            .Include(r => r.Solutions)
                .ThenInclude(s => s.Allocations)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IList<OptimizationRun>> GetAllByFarmAsync(
        int farmId, CancellationToken ct = default) =>
        await context.OptimizationRuns
            .Include(r => r.Farm)
            .Where(r => r.FarmId == farmId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task<IList<OptimizationRun>> GetAllByUserAsync(
        int userId, CancellationToken ct = default) =>
        await context.OptimizationRuns
            .Include(r => r.Farm)
            .Where(r => r.Farm!.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task<IList<OptimizationRun>> GetAllAsync(CancellationToken ct = default) =>
        await context.OptimizationRuns
            .Include(r => r.Farm)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public Task<OptimizationSolution?> GetSolutionByIdAsync(int solutionId, CancellationToken ct = default) =>
        context.OptimizationSolutions
            .Include(s => s.Allocations)
            .FirstOrDefaultAsync(s => s.Id == solutionId, ct);

    public void Add(OptimizationRun run) => context.OptimizationRuns.Add(run);
    public void Update(OptimizationRun run) => context.OptimizationRuns.Update(run);
    public void Remove(OptimizationRun run) => context.OptimizationRuns.Remove(run);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        context.SaveChangesAsync(ct);
}
