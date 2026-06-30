namespace CropRotation.Application.Commands.Crops.UpdateCropHistoricalData;

public record UpdateCropHistoricalDataRequest(
    int CropId,
    int HistoryId,
    string Safra,
    decimal YieldKgPerHa,
    decimal PricePerKg,
    decimal CostPerHa);
