namespace CropRotation.Application.Commands.Crops.AddCropHistoricalData;

public record AddCropHistoricalDataRequest(
    int CropId,
    int Year,
    string Safra,
    string UF,
    decimal YieldKgPerHa,
    decimal PricePerKg,
    decimal CostPerHa);
