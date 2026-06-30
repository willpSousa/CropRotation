namespace CropRotation.Application.Commands.Crops.RotationAdjustment;

public record AddRotationAdjustmentRequest(
    int CropId,
    int? PrecedingCropId,
    decimal YieldFactor);

public record UpdateRotationAdjustmentRequest(
    int CropId,
    int AdjustmentId,
    decimal YieldFactor);
