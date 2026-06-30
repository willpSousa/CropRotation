using AutoMapper;
using CropRotation.Application.Commands.Crops.AddCropHistoricalData;
using CropRotation.Application.Commands.Crops.CreateCrop;
using CropRotation.Application.Commands.Crops.ImportCrops;
using CropRotation.Application.Commands.Crops.RotationAdjustment;
using CropRotation.Application.Commands.Crops.UpdateCropHistoricalData;
using CropRotation.Application.DTOs;
using CropRotation.Application.Interfaces;
using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Exceptions;
using CropRotation.Domain.Interfaces.Repositories;
using FluentValidation;

namespace CropRotation.Application.Services;

public class CropService(
    ICropRepository repository,
    IExcelImportService excelImportService,
    IMapper mapper,
    IValidator<CreateCropRequest> createValidator,
    IValidator<AddCropHistoricalDataRequest> historyValidator,
    IValidator<UpdateCropHistoricalDataRequest> updateHistoryValidator) : ICropService
{
    public async Task<IList<CropDto>> GetAllAsync(bool activeOnly = true, CancellationToken ct = default)
    {
        var crops = await repository.GetAllAsync(activeOnly, ct);
        return mapper.Map<IList<CropDto>>(crops);
    }

    public async Task<(CropDto? Crop, IList<CropHistoricalDataDto> History)> GetWithHistoryAsync(
        int cropId, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdWithHistoryAsync(cropId, ct);
        if (crop is null)
        {
            return (null, []);
        }

        var cropDto = mapper.Map<CropDto>(crop);
        var historyDto = mapper.Map<IList<CropHistoricalDataDto>>(crop.HistoricalData);
        return (cropDto, historyDto);
    }

    public async Task<CropDto> CreateAsync(CreateCropRequest request, CancellationToken ct = default)
    {
        await createValidator.ValidateAndThrowAsync(request, ct);

        if (await repository.CodeExistsAsync(request.Code, ct: ct))
        {
            throw new DomainException($"A crop with code '{request.Code}' already exists.");
        }

        var crop = Crop.Create(request.Name, request.Code, request.Description);
        repository.Add(crop);
        await repository.SaveChangesAsync(ct);
        return mapper.Map<CropDto>(crop);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Crop {id} not found.");

        repository.Remove(crop);
        await repository.SaveChangesAsync(ct);
    }

    public async Task<CropHistoricalDataDto> AddHistoricalDataAsync(
        AddCropHistoricalDataRequest request, CancellationToken ct = default)
    {
        await historyValidator.ValidateAndThrowAsync(request, ct);

        var crop = await repository.GetByIdWithHistoryAsync(request.CropId, ct)
            ?? throw new DomainException($"Crop {request.CropId} not found.");

        var data = crop.AddHistoricalData(
            request.Year, request.Safra, request.UF,
            request.YieldKgPerHa, request.PricePerKg, request.CostPerHa);

        repository.Update(crop);
        await repository.SaveChangesAsync(ct);
        return mapper.Map<CropHistoricalDataDto>(data);
    }

    public async Task<CropHistoricalDataDto> UpdateHistoricalDataAsync(
        UpdateCropHistoricalDataRequest request, CancellationToken ct = default)
    {
        await updateHistoryValidator.ValidateAndThrowAsync(request, ct);

        var crop = await repository.GetByIdWithHistoryAsync(request.CropId, ct)
            ?? throw new DomainException($"Crop {request.CropId} not found.");

        var entry = crop.HistoricalData.FirstOrDefault(h => h.Id == request.HistoryId)
            ?? throw new KeyNotFoundException($"Historical data {request.HistoryId} not found.");

        entry.Update(request.Safra, request.YieldKgPerHa, request.PricePerKg, request.CostPerHa);

        repository.Update(crop);
        await repository.SaveChangesAsync(ct);
        return mapper.Map<CropHistoricalDataDto>(entry);
    }

    public async Task DeleteHistoricalDataAsync(int cropId, int historyId, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdWithHistoryAsync(cropId, ct)
            ?? throw new DomainException($"Crop {cropId} not found.");

        crop.RemoveHistoricalData(historyId);

        repository.Update(crop);
        await repository.SaveChangesAsync(ct);
    }

    public async Task<ImportCropsResultDto> ImportAsync(ImportCropsRequest request, CancellationToken ct = default)
    {
        using var stream = new MemoryStream(request.FileContent);
        var parsed = excelImportService.ParseCropsFile(stream);

        var errors = new List<string>(parsed.ParseErrors);
        var cropsCreated = 0;
        var cropsUpdated = 0;
        var histAdded = 0;
        var histUpdated = 0;

        var cropMap = new Dictionary<string, Crop>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in parsed.Crops)
        {
            var existing = await repository.GetByCodeWithHistoryAsync(row.Code, ct);
            if (existing is null)
            {
                var crop = Crop.Create(row.Name, row.Code, row.Description);
                if (!row.IsActive)
                {
                    crop.Deactivate();
                }

                repository.Add(crop);
                cropMap[row.Code.ToUpperInvariant()] = crop;
                cropsCreated++;
            }
            else
            {
                existing.Update(row.Name, row.Code, row.Description);
                if (row.IsActive)
                {
                    existing.Activate();
                }
                else
                {
                    existing.Deactivate();
                }

                repository.Update(existing);
                cropMap[row.Code.ToUpperInvariant()] = existing;
                cropsUpdated++;
            }
        }

        await repository.SaveChangesAsync(ct);

        foreach (var row in parsed.HistoricalData)
        {
            var key = row.CropCode.ToUpperInvariant();
            if (!cropMap.TryGetValue(key, out var crop))
            {
                errors.Add($"Histórico linha {row.RowNumber}: cultura com código '{row.CropCode}' não encontrada.");
                continue;
            }

            var normalizedUF = row.UF.Trim().ToUpperInvariant();
            var existingEntry = crop.HistoricalData
                .FirstOrDefault(h => h.Year == row.Year && h.UF == normalizedUF);
            if (existingEntry is not null)
            {
                existingEntry.Update(row.Safra, row.YieldKgPerHa, row.PricePerKg, row.CostPerHa);
                histUpdated++;
            }
            else
            {
                crop.AddHistoricalData(
                    row.Year, row.Safra, row.UF,
                    row.YieldKgPerHa, row.PricePerKg, row.CostPerHa);
                histAdded++;
            }
        }

        await repository.SaveChangesAsync(ct);

        var adjAdded = 0;
        var adjUpdated = 0;

        foreach (var row in parsed.RotationAdjustments)
        {
            var followingKey = row.FollowingCropCode.ToUpperInvariant();
            if (!cropMap.TryGetValue(followingKey, out var followingCrop))
            {
                errors.Add($"Ajustes linha {row.RowNumber}: cultura seguinte '{row.FollowingCropCode}' não encontrada.");
                continue;
            }

            int? precedingCropId = null;
            if (row.PrecedingCropCode is not null)
            {
                var precedingKey = row.PrecedingCropCode.ToUpperInvariant();
                if (!cropMap.TryGetValue(precedingKey, out var precedingCrop))
                {
                    errors.Add($"Ajustes linha {row.RowNumber}: cultura precedente '{row.PrecedingCropCode}' não encontrada.");
                    continue;
                }
                precedingCropId = precedingCrop.Id;
            }

            var existing = followingCrop.RotationAdjustments
                .FirstOrDefault(a => a.PrecedingCropId == precedingCropId);

            if (existing is not null)
            {
                existing.Update(row.YieldFactor);
                adjUpdated++;
            }
            else
            {
                var adj = Domain.Aggregates.Crops.RotationYieldAdjustment.Create(
                    followingCrop.Id, row.YieldFactor, precedingCropId);
                followingCrop.AddRotationAdjustment(adj);
                adjAdded++;
            }
        }

        await repository.SaveChangesAsync(ct);

        return new ImportCropsResultDto(cropsCreated, cropsUpdated, histAdded, histUpdated, errors, adjAdded, adjUpdated);
    }

    public async Task<IList<RotationYieldAdjustmentDto>> GetRotationAdjustmentsAsync(int cropId, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdWithHistoryAsync(cropId, ct);
        if (crop is null) return [];
        return mapper.Map<IList<RotationYieldAdjustmentDto>>(crop.RotationAdjustments);
    }

    public async Task<RotationYieldAdjustmentDto> AddRotationAdjustmentAsync(AddRotationAdjustmentRequest request, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdWithHistoryAsync(request.CropId, ct)
            ?? throw new DomainException($"Crop {request.CropId} not found.");

        var adj = Domain.Aggregates.Crops.RotationYieldAdjustment.Create(
            request.CropId, request.YieldFactor, request.PrecedingCropId);

        crop.AddRotationAdjustment(adj);
        repository.Update(crop);
        await repository.SaveChangesAsync(ct);
        return mapper.Map<RotationYieldAdjustmentDto>(adj);
    }

    public async Task<RotationYieldAdjustmentDto> UpdateRotationAdjustmentAsync(UpdateRotationAdjustmentRequest request, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdWithHistoryAsync(request.CropId, ct)
            ?? throw new DomainException($"Crop {request.CropId} not found.");

        var adj = crop.RotationAdjustments.FirstOrDefault(a => a.Id == request.AdjustmentId)
            ?? throw new KeyNotFoundException($"Rotation adjustment {request.AdjustmentId} not found.");

        adj.Update(request.YieldFactor);
        repository.Update(crop);
        await repository.SaveChangesAsync(ct);
        return mapper.Map<RotationYieldAdjustmentDto>(adj);
    }

    public async Task DeleteRotationAdjustmentAsync(int cropId, int adjustmentId, CancellationToken ct = default)
    {
        var crop = await repository.GetByIdWithHistoryAsync(cropId, ct)
            ?? throw new DomainException($"Crop {cropId} not found.");

        crop.RemoveRotationAdjustment(adjustmentId);
        repository.Update(crop);
        await repository.SaveChangesAsync(ct);
    }
}
