using CropRotation.Application.Commands.Optimizations.CreateOptimizationRun;
using CropRotation.Application.DTOs;

namespace CropRotation.Application.Services;

public interface IOptimizationService
{
    Task<IList<OptimizationRunDto>> GetAllAsync(int? farmId, int? userId, CancellationToken ct = default);
    Task<OptimizationRunDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OptimizationRunDto> CreateAsync(CreateOptimizationRunRequest request, CancellationToken ct = default);
    Task<EfficientFrontierDto> RunAsync(int runId, CancellationToken ct = default);
    Task<EfficientFrontierDto?> GetFrontierAsync(int runId, CancellationToken ct = default);
    Task<OptimizationSolutionDto?> GetSolutionDetailAsync(int solutionId, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
