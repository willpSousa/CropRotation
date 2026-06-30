using CropRotation.Domain.Common;

namespace CropRotation.Domain.Aggregates.Optimizations;

/// <summary>
/// Represents the area (ha) allocated to one rotation pair (i→j) in a given solution.
/// Corresponds to x_{i,1,j} in the objective function.
/// </summary>
public class SolutionAllocation : Entity
{
    public int OptimizationSolutionId { get; private set; }

    /// <summary>Crop planted in year 1 of the rotation sequence.</summary>
    public int CropYear1Id { get; private set; }

    /// <summary>Name snapshot of CropYear1 at the time the optimization was run.</summary>
    public string CropYear1Name { get; private set; } = string.Empty;

    /// <summary>Crop planted in year 2 of the rotation sequence (follows CropYear1).</summary>
    public int CropYear2Id { get; private set; }

    /// <summary>Name snapshot of CropYear2 at the time the optimization was run.</summary>
    public string CropYear2Name { get; private set; } = string.Empty;

    /// <summary>Hectares allocated to this rotation (x_{i,1,j} value from LP solution).</summary>
    public decimal AreaHa { get; private set; }

    /// <summary>Expected net return per hectare for this rotation (NR_{i,1,j}).</summary>
    public decimal NetReturnPerHa { get; private set; }

    /// <summary>TotalNetReturn = AreaHa * NetReturnPerHa.</summary>
    public decimal TotalNetReturn => AreaHa * NetReturnPerHa;

    public bool IsMonoculture => CropYear1Id == CropYear2Id;

    protected SolutionAllocation() { }

    public static SolutionAllocation Create(
        int solutionId,
        int cropYear1Id, string cropYear1Name,
        int cropYear2Id, string cropYear2Name,
        decimal areaHa, decimal netReturnPerHa) => new SolutionAllocation
        {
            OptimizationSolutionId = solutionId,
            CropYear1Id = cropYear1Id,
            CropYear1Name = cropYear1Name,
            CropYear2Id = cropYear2Id,
            CropYear2Name = cropYear2Name,
            AreaHa = areaHa,
            NetReturnPerHa = netReturnPerHa
        };
}
