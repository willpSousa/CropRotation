using CropRotation.Domain.Common;

namespace CropRotation.Domain.Aggregates.Optimizations;

/// <summary>
/// One point on the efficient frontier produced by the Target MOTAD model.
/// Each solution represents the optimal crop rotation allocation for a given risk level h.
/// </summary>
public class OptimizationSolution : Entity
{
    private readonly List<SolutionAllocation> _allocations = [];

    public int OptimizationRunId { get; private set; }
    public int SolutionNumber { get; private set; }

    /// <summary>Total 2-year net income ($/farm) for this solution.</summary>
    public decimal TotalIncome { get; private set; }

    /// <summary>Risk level h used as RHS of Eq. (9). Max h = unconstrained LP solution.</summary>
    public decimal RiskMeasureH { get; private set; }

    /// <summary>Mean absolute deviation (M = 2h) around the target income level.</summary>
    public decimal MeanAbsoluteDeviation { get; private set; }

    /// <summary>True if this solution lies on the non-dominated efficient frontier.</summary>
    public bool IsEfficientFrontier { get; private set; }

    public IList<SolutionAllocation> Allocations => _allocations.AsReadOnly();

    protected OptimizationSolution() { }

    public static OptimizationSolution Create(
        int optimizationRunId, int solutionNumber,
        decimal totalIncome, decimal riskMeasureH,
        IEnumerable<SolutionAllocation> allocations,
        bool isEfficientFrontier = true)
    {
        var solution = new OptimizationSolution
        {
            OptimizationRunId = optimizationRunId,
            SolutionNumber = solutionNumber,
            TotalIncome = totalIncome,
            RiskMeasureH = riskMeasureH,
            // Eq. (10): h = D = M/2  →  M = 2h
            MeanAbsoluteDeviation = riskMeasureH * 2,
            IsEfficientFrontier = isEfficientFrontier
        };

        solution._allocations.AddRange(allocations);
        return solution;
    }

    /// <summary>Total allocated area across all rotations (should equal TFA).</summary>
    public decimal TotalAllocatedAreaHa => _allocations.Sum(a => a.AreaHa);
}
