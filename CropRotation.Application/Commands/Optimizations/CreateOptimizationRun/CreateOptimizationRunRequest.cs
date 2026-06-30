namespace CropRotation.Application.Commands.Optimizations.CreateOptimizationRun;

public record CropMinAreaRequest(int CropId, decimal MinAreaHa);

public record CreateOptimizationRunRequest(
    int FarmId,
    string Name,
    decimal TargetIncome,
    IList<int> CropIds,
    int RiskSteps = 10,
    bool AllowMonoculture = true,
    IList<CropMinAreaRequest>? MinAreaConstraints = null,
    string? Notes = null);
