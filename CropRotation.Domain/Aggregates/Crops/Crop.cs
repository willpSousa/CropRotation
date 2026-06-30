using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Crops;

public class Crop : AggregateRoot
{
    private readonly List<CropHistoricalData> _historicalData = [];
    private readonly List<RotationYieldAdjustment> _rotationAdjustments = [];

    public string Name { get; private set; } = default;
    public string Code { get; private set; } = default;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    public IList<CropHistoricalData> HistoricalData => _historicalData.AsReadOnly();

    /// <summary>Adjustments that apply when THIS crop follows another crop (as the following crop).</summary>
    public IList<RotationYieldAdjustment> RotationAdjustments => _rotationAdjustments.AsReadOnly();

    protected Crop() { }

    public static Crop Create(string name, string code, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Crop name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Crop code cannot be empty.");
        }

        return new Crop
        {
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Description = description?.Trim(),
            IsActive = true
        };
    }

    public void Update(string name, string code, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Crop name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Crop code cannot be empty.");
        }

        Name = name.Trim();
        Code = code.Trim().ToUpperInvariant();
        Description = description?.Trim();
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    public CropHistoricalData AddHistoricalData(
        int year, string safra, string uf,
        decimal yieldKgPerHa, decimal pricePerKg, decimal costPerHa)
    {
        var normalizedUF = uf.Trim().ToUpperInvariant();
        if (_historicalData.Any(h => h.Year == year && h.UF == normalizedUF))
        {
            throw new DomainException(
                $"Historical data for year {year} ({normalizedUF}) already exists for crop '{Name}'.");
        }

        var data = CropHistoricalData.Create(Id, year, safra, normalizedUF, yieldKgPerHa, pricePerKg, costPerHa);
        _historicalData.Add(data);
        return data;
    }

    /// <summary>
    /// Filters historical data by UF and prepares annual records for the optimizer.
    /// Replaces the in-memory collection. Changes are NOT persisted.
    /// </summary>
    public void PrepareHistoryForOptimization(string uf)
    {
        var normalizedUF = uf?.Trim().ToUpperInvariant() ?? string.Empty;
        var aggregated = _historicalData
            .Where(h => h.UF == normalizedUF)
            .Select(h => CropHistoricalData.CreateAggregated(
                Id, h.Year, h.YieldKgPerHa, h.PricePerKg, h.CostPerHa))
            .ToList();

        _historicalData.Clear();
        _historicalData.AddRange(aggregated);
    }

    public void RemoveHistoricalData(int historyId)
    {
        var entry = _historicalData.FirstOrDefault(h => h.Id == historyId)
            ?? throw new DomainException($"Historical data record {historyId} not found for crop '{Name}'.");

        _historicalData.Remove(entry);
    }

    public void AddRotationAdjustment(RotationYieldAdjustment adjustment)
    {
        if (_rotationAdjustments.Any(r => r.PrecedingCropId == adjustment.PrecedingCropId))
        {
            throw new DomainException(
                $"Rotation adjustment for preceding crop {adjustment.PrecedingCropId} already exists.");
        }

        _rotationAdjustments.Add(adjustment);
    }

    public void RemoveRotationAdjustment(int adjustmentId)
    {
        var adj = _rotationAdjustments.FirstOrDefault(a => a.Id == adjustmentId)
            ?? throw new DomainException($"Rotation adjustment {adjustmentId} not found for crop '{Name}'.");

        _rotationAdjustments.Remove(adj);
    }
}
