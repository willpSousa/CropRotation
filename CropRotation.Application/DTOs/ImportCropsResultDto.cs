namespace CropRotation.Application.DTOs;

public record ImportCropsResultDto(
    int CropsCreated,
    int CropsUpdated,
    int HistoricalDataAdded,
    int HistoricalDataUpdated,
    IList<string> Errors,
    int AdjustmentsAdded = 0,
    int AdjustmentsUpdated = 0);
