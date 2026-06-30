using CropRotation.Domain.Aggregates.Crops;

namespace CropRotation.Domain.Services;

/// <summary>
/// Computes net return (NR) values for each rotation pair, incorporating agronomic yield factors:
///   NR base    = Price * Yield − VariableCost
///   NR rotação = Price * (Yield * YieldFactor) − VariableCost
/// </summary>
public class NetReturnCalculatorService
{

    /// <summary>
    /// Computes mean expected NR per ha for all (i→j) rotation pairs.
    /// Used as objective function coefficients.
    /// </summary>
    public Dictionary<(int i, int j), double> ComputeMeanNetReturns(IList<Crop> crops)
    {
        var result = new Dictionary<(int, int), double>();

        foreach (var cropI in crops)
        {
            foreach (var cropJ in crops)
            {
                var inRotation = cropI.Id != cropJ.Id;
                var adjustment = inRotation ? GetAdjustment(cropJ, cropI.Id) : null;

                var nrI = ComputeNr(cropI, null);         // cultura i no ano 1 (precedente, sem ajuste)
                var nrJ = ComputeNr(cropJ, adjustment);   // cultura j no ano 2 (seguinte, com ajuste)
                result[(cropI.Id, cropJ.Id)] = nrI + nrJ; // total 2 anos por ha (Eq. 1 do artigo)
            }
        }

        return result;
    }

    /// <summary>
    /// Computes historical NR per ha for all (i→j) pairs and all historical years k.
    /// Used as coefficients in the risk constraints (Eq. 8).
    /// </summary>
    public Dictionary<(int i, int j, int year), double> ComputeHistoricalNetReturns(
        IList<Crop> crops)
    {
        var result = new Dictionary<(int, int, int), double>();

        var allYears = crops
            .SelectMany(c => c.HistoricalData.Select(h => h.Year))
            .Distinct()
            .OrderBy(y => y)
            .ToList();

        foreach (var cropI in crops)
        {
            foreach (var cropJ in crops)
            {
                var inRotation = cropI.Id != cropJ.Id;
                var adjustment = inRotation ? GetAdjustment(cropJ, cropI.Id) : null;

                foreach (var year in allYears)
                {
                    var histI = cropI.HistoricalData.FirstOrDefault(h => h.Year == year);
                    var histJ = cropJ.HistoricalData.FirstOrDefault(h => h.Year == year);
                    if (histI is null || histJ is null)
                    {
                        continue;
                    }

                    var nrI = ComputeNrByYear(histI, null);          // cultura i no ano 1 (base)
                    var nrJ = ComputeNrByYear(histJ, adjustment);    // cultura j no ano 2 (ajustado)
                    result[(cropI.Id, cropJ.Id, year)] = nrI + nrJ;     // total 2 anos por ha (Eq. 8)
                }
            }
        }

        return result;
    }

    private double ComputeNr(Crop crop, RotationYieldAdjustment? adjustment)
    {
        if (!crop.HistoricalData.Any())
        {
            return 0;
        }

        var lastYearData = crop
            .HistoricalData
            .MaxBy(w => w.Year);

        return ComputeNrByYear(lastYearData!, adjustment);
    }

    private double ComputeNrByYear(CropHistoricalData h, RotationYieldAdjustment? adjustment)
    {
        var yield = (double)h.YieldKgPerHa;
        var price = (double)h.PricePerKg;
        var cost = (double)h.CostPerHa;

        if (adjustment is not null)
        {
            yield *= (double)adjustment.YieldFactor;
        }

        return price * yield - cost;
    }

    private static RotationYieldAdjustment? GetAdjustment(Crop followingCrop, int precedingCropId)
    {
        var specific = followingCrop.RotationAdjustments.FirstOrDefault(a => a.PrecedingCropId == precedingCropId);

        if (specific is not null)
        {
            return specific;
        }

        return followingCrop.RotationAdjustments
            .FirstOrDefault(a => a.PrecedingCropId is null);
    }
}
