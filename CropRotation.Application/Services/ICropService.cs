using CropRotation.Application.Commands.Crops.AddCropHistoricalData;
using CropRotation.Application.Commands.Crops.CreateCrop;
using CropRotation.Application.Commands.Crops.ImportCrops;
using CropRotation.Application.Commands.Crops.RotationAdjustment;
using CropRotation.Application.Commands.Crops.UpdateCropHistoricalData;
using CropRotation.Application.DTOs;

namespace CropRotation.Application.Services;

public interface ICropService
{
    Task<IList<CropDto>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default);
    Task<(CropDto? Crop, IList<CropHistoricalDataDto> History)> GetWithHistoryAsync(int cropId, CancellationToken ct = default);
    Task<CropDto> CreateAsync(CreateCropRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<CropHistoricalDataDto> AddHistoricalDataAsync(AddCropHistoricalDataRequest request, CancellationToken ct = default);
    Task<CropHistoricalDataDto> UpdateHistoricalDataAsync(UpdateCropHistoricalDataRequest request, CancellationToken ct = default);
    Task DeleteHistoricalDataAsync(int cropId, int historyId, CancellationToken ct = default);
    Task<ImportCropsResultDto> ImportAsync(ImportCropsRequest request, CancellationToken ct = default);

    Task<IList<RotationYieldAdjustmentDto>> GetRotationAdjustmentsAsync(int cropId, CancellationToken ct = default);
    Task<RotationYieldAdjustmentDto> AddRotationAdjustmentAsync(AddRotationAdjustmentRequest request, CancellationToken ct = default);
    Task<RotationYieldAdjustmentDto> UpdateRotationAdjustmentAsync(UpdateRotationAdjustmentRequest request, CancellationToken ct = default);
    Task DeleteRotationAdjustmentAsync(int cropId, int adjustmentId, CancellationToken ct = default);
}
