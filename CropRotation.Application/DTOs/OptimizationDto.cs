using CropRotation.Domain.Aggregates.Optimizations;

namespace CropRotation.Application.DTOs;

public record OptimizationRunDto(
    int Id,
    int FarmId,
    int FarmUserId,
    string FarmName,
    string Name,
    decimal TargetIncome,
    int RiskSteps,
    IList<int> CropIds,
    OptimizationStatus Status,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    string? ErrorMessage,
    string? Notes);

public record OptimizationSolutionDto(
    int Id,
    int OptimizationRunId,
    int SolutionNumber,
    decimal TotalIncome,
    decimal RiskMeasureH,
    decimal MeanAbsoluteDeviation,
    bool IsEfficientFrontier,
    IList<SolutionAllocationDto> Allocations);

public record SolutionAllocationDto(
    int Id,
    int CropYear1Id,
    string CropYear1Name,
    int CropYear2Id,
    string CropYear2Name,
    decimal AreaHa,
    decimal NetReturnPerHa,
    decimal TotalNetReturn,
    bool IsMonoculture);

public record EfficientFrontierDto(
    int RunId,
    string RunName,
    IList<FrontierPointDto> Points);

public record FrontierPointDto(
    int Id,
    int SolutionNumber,
    decimal TotalIncome,
    decimal RiskMeasureH,
    decimal MeanAbsoluteDeviation);

public record RotationConstraintDto(
    int Id,
    int OptimizationRunId,
    ConstraintType Type,
    int? CropYear1Id,
    int? CropYear2Id,
    int? CropId,
    decimal Value,
    bool IsActive);
