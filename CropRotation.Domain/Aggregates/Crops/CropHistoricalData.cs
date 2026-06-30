using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Crops;

/// <summary>
/// Annual observed price/yield/cost data for a crop in a specific UF (state).
/// Used to build historical net return series for Target MOTAD risk constraints (Eq. 8).
/// </summary>
public class CropHistoricalData : Entity
{
    public int CropId { get; private set; }
    public int Year { get; private set; }

    /// <summary>Harvest season label for display (e.g. "2003/2004").</summary>
    public string Safra { get; private set; } = default!;

    public string UF { get; private set; } = default!;

    /// <summary>Observed crop yield in kg/ha for this year.</summary>
    public decimal YieldKgPerHa { get; private set; }

    /// <summary>Observed market price in $/kg for this year.</summary>
    public decimal PricePerKg { get; private set; }

    /// <summary>Total compiled cost per hectare ($/ha) — all variable input costs combined.</summary>
    public decimal CostPerHa { get; private set; }

    protected CropHistoricalData() { }

    internal static CropHistoricalData Create(
        int cropId, int year, string safra, string uf,
        decimal yieldKgPerHa, decimal pricePerKg, decimal costPerHa)
    {
        if (year < 1900 || year > DateTime.UtcNow.Year)
            throw new DomainException($"Invalid year: {year}.");

        if (string.IsNullOrWhiteSpace(safra))
            throw new DomainException("Safra label cannot be empty.");

        if (string.IsNullOrWhiteSpace(uf) || uf.Trim().Length != 2)
            throw new DomainException($"Invalid UF: '{uf}'. Must be a 2-character Brazilian state code.");

        if (yieldKgPerHa < 0)
            throw new DomainException("Yield cannot be negative.");

        if (pricePerKg < 0)
            throw new DomainException("Price cannot be negative.");

        if (costPerHa < 0)
            throw new DomainException("Cost cannot be negative.");

        return new CropHistoricalData
        {
            CropId = cropId,
            Year = year,
            Safra = safra.Trim(),
            UF = uf.Trim().ToUpperInvariant(),
            YieldKgPerHa = yieldKgPerHa,
            PricePerKg = pricePerKg,
            CostPerHa = costPerHa
        };
    }

    /// <summary>Creates an aggregated annual instance for use by the optimizer. Not persisted.</summary>
    internal static CropHistoricalData CreateAggregated(
        int cropId, int year,
        decimal yieldKgPerHa, decimal pricePerKg, decimal costPerHa) => new()
        {
            CropId = cropId,
            Year = year,
            Safra = string.Empty,
            UF = string.Empty,
            YieldKgPerHa = yieldKgPerHa,
            PricePerKg = pricePerKg,
            CostPerHa = costPerHa
        };

    public void Update(string safra, decimal yieldKgPerHa, decimal pricePerKg, decimal costPerHa)
    {
        if (string.IsNullOrWhiteSpace(safra))
            throw new DomainException("Safra label cannot be empty.");

        Safra = safra.Trim();
        YieldKgPerHa = yieldKgPerHa;
        PricePerKg = pricePerKg;
        CostPerHa = costPerHa;
    }

    /// <summary>
    /// Computes the net return per hectare.
    /// NR = Price * Yield - Cost
    /// </summary>
    public decimal ComputeNetReturnPerHa() => PricePerKg * YieldKgPerHa - CostPerHa;
}
