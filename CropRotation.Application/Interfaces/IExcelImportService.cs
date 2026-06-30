namespace CropRotation.Application.Interfaces;

public interface IExcelImportService
{
    ExcelImportData ParseCropsFile(Stream fileStream);
    byte[] GenerateImportTemplate();
}

public record ExcelImportData(
    IList<CropImportRow> Crops,
    IList<CropHistoricalDataImportRow> HistoricalData,
    IList<RotationAdjustmentImportRow> RotationAdjustments,
    IList<string> ParseErrors);

public record CropImportRow(
    string Name,
    string Code,
    string? Description,
    bool IsActive,
    int RowNumber);

public record CropHistoricalDataImportRow(
    string CropCode,
    int Year,
    string Safra,
    string UF,
    decimal YieldKgPerHa,
    decimal PricePerKg,
    decimal CostPerHa,
    int RowNumber);

public record RotationAdjustmentImportRow(
    string FollowingCropCode,
    string? PrecedingCropCode,
    decimal YieldFactor,
    int RowNumber);
