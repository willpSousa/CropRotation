using CropRotation.Domain.Aggregates.Optimizations;

namespace CropRotation.Domain.Interfaces.Repositories;

public interface IOptimizationRunRepository
{
    Task<OptimizationRun?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OptimizationRun?> GetByIdWithSolutionsAsync(int id, CancellationToken ct = default);
    Task<IList<OptimizationRun>> GetAllByFarmAsync(int farmId, CancellationToken ct = default);
    Task<IList<OptimizationRun>> GetAllByUserAsync(int userId, CancellationToken ct = default);
    Task<IList<OptimizationRun>> GetAllAsync(CancellationToken ct = default);
    Task<OptimizationSolution?> GetSolutionByIdAsync(int solutionId, CancellationToken ct = default);
    void Add(OptimizationRun run);
    void Update(OptimizationRun run);
    void Remove(OptimizationRun run);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
