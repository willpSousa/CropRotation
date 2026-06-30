using AutoMapper;
using CropRotation.Application.DTOs;
using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Aggregates.Farms;
using CropRotation.Domain.Aggregates.Optimizations;

namespace CropRotation.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Farm
        CreateMap<Farm, FarmDto>()
            .ConstructUsing(src => new FarmDto(
                src.Id, src.UserId, src.Name, src.TotalAreaHa, src.UF, src.Location, src.CreatedAt));

        // Crop
        CreateMap<Crop, CropDto>()
            .ConstructUsing(src => new CropDto(src.Id, src.Name, src.Code, src.Description, src.IsActive));

        // RotationYieldAdjustment
        CreateMap<RotationYieldAdjustment, RotationYieldAdjustmentDto>()
            .ConstructUsing(src => new RotationYieldAdjustmentDto(
                src.Id, src.FollowingCropId, src.PrecedingCropId,
                src.YieldFactor));

        // CropHistoricalData
        CreateMap<CropHistoricalData, CropHistoricalDataDto>()
            .ConstructUsing(src => new CropHistoricalDataDto(
                src.Id, src.CropId, src.Year, src.Safra, src.UF,
                src.YieldKgPerHa, src.PricePerKg, src.CostPerHa,
                src.ComputeNetReturnPerHa()));

        // OptimizationRun
        CreateMap<OptimizationRun, OptimizationRunDto>()
            .ConstructUsing(src =>
                new OptimizationRunDto(
                    src.Id, src.FarmId,
                    src.Farm != null ? src.Farm.UserId : 0,
                    src.Farm != null ? src.Farm.Name : string.Empty, src.Name,
                    src.TargetIncome, src.RiskSteps,
                    src.CropIds, src.Status,
                    src.CreatedAt, src.CompletedAt, src.ErrorMessage, src.Notes));

        // EfficientFrontier from OptimizationRun
        CreateMap<OptimizationRun, EfficientFrontierDto>()
            .ConstructUsing(src => new EfficientFrontierDto(
                src.Id, src.Name,
                src.Solutions
                    .Where(s => s.IsEfficientFrontier)
                    .OrderBy(s => s.RiskMeasureH)
                    .Select(s => new FrontierPointDto(
                        s.Id, s.SolutionNumber, s.TotalIncome, s.RiskMeasureH, s.MeanAbsoluteDeviation))
                    .ToList()));

        // RotationConstraint
        CreateMap<RotationConstraint, RotationConstraintDto>()
            .ConstructUsing(src => new RotationConstraintDto(
                src.Id, src.OptimizationRunId, src.Type,
                src.CropYear1Id, src.CropYear2Id, src.CropId,
                src.Value, src.IsActive));
    }
}
