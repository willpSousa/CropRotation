using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Aggregates.Optimizations;

namespace CropRotation.Domain.Interfaces.Services;

/// <summary>
/// Contract for the Target MOTAD crop rotation solver.
/// The implementation (in Infrastructure) uses Google OR-Tools GLOP.
/// </summary>
public interface ICropRotationSolver
{
    /// <summary>
    /// Solves the Target MOTAD model for a range of risk levels (h from hMax to 0).
    /// Returns one SolverSolutionPoint per step, forming the efficient frontier.
    /// </summary>
    IList<SolverSolutionPoint> Solve(SolverRequest request);
}

/// <summary>
/// Input to the solver: all domain data needed to build the LP model.
/// </summary>
public class SolverRequest
{
    /// <summary>Total farm area in hectares (TFA in the model).</summary>
    public required double TotalAreaHa { get; init; }

    /// <summary>Whole-farm 2-year income target in $ (T in Eq. 8).</summary>
    public required double TargetIncome { get; init; }

    /// <summary>Crops with full historical data loaded (used for NR coefficients).</summary>
    public required IList<Crop> Crops { get; init; }

    /// <summary>
    /// Historical net returns per hectare per rotation per year.
    /// Key: (cropYear1Id, cropYear2Id, historicalYear).
    /// Value: NR_{i,j,k} in $/ha (already adjusted for rotation yield benefits).
    /// </summary>
    public required Dictionary<(int i, int j, int year), double> HistoricalNetReturns { get; init; }

    /// <summary>
    /// Expected (mean) net returns per hectare per rotation.
    /// Key: (cropYear1Id, cropYear2Id). Value: NR_{i,j} in $/ha.
    /// </summary>
    public required Dictionary<(int i, int j), double> MeanNetReturns { get; init; }

    /// <summary>Number of points to compute on the efficient frontier.</summary>
    public int Steps { get; init; } = 10;

    /// <summary>Side constraints to apply (Eq. 5, 6, 7).</summary>
    public IList<RotationConstraint> Constraints { get; init; } = [];
}

/// <summary>
/// One point on the efficient frontier returned by the solver.
/// </summary>
public class SolverSolutionPoint
{
    public int SolutionNumber { get; init; }

    /// <summary>Risk level h used as RHS of Eq. (9).</summary>
    public double RiskMeasureH { get; init; }

    /// <summary>Optimal total 2-year net income for this h.</summary>
    public double TotalIncome { get; init; }

    /// <summary>Area (ha) allocated to each rotation. Key: (cropYear1Id, cropYear2Id).</summary>
    public required Dictionary<(int i, int j), double> AreaByRotation { get; init; }

    /// <summary>False if no optimal solution was found for this h (infeasible or unbounded).</summary>
    public bool IsOptimal { get; init; }
}
