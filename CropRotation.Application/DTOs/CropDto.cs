namespace CropRotation.Application.DTOs;

public record CropDto(
    int Id,
    string Name,
    string Code,
    string? Description,
    bool IsActive);

public record CropHistoricalDataDto(
    int Id,
    int CropId,
    int Year,
    string Safra,
    string UF,
    decimal YieldKgPerHa,
    decimal PricePerKg,
    decimal CostPerHa,
    decimal NetReturnPerHa);

public record RotationYieldAdjustmentDto(
    int Id,
    int FollowingCropId,
    int? PrecedingCropId,
    decimal YieldFactor);
