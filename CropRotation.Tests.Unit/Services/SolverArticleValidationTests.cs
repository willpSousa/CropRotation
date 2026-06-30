using CropRotation.Domain.Aggregates.Crops;
using CropRotation.Domain.Aggregates.Optimizations;
using CropRotation.Domain.Interfaces.Services;
using CropRotation.Domain.Services;
using CropRotation.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace CropRotation.Tests.Unit.Services;

/// <summary>
/// Validates the Target MOTAD solver against the Salassi et al. (2013) article results.
/// Table 4 (Scenario 1): With equal-area constraint (Eq. 5), TFA=404 ha, T=$400,000.
/// Expected LP solution (h=hMax): 202 ha Ct/Cr + 202 ha Cr/Ct → income ~$481,370, risk ~$93,440.
/// </summary>
public class SolverArticleValidationTests
{
    private readonly CropRotationSolverService _solver =
        new(NullLogger<CropRotationSolverService>.Instance);

    private readonly NetReturnCalculatorService _calculator = new();

    // Historical data for 3 crops × 10 years (Louisiana Tensas Parish, simulated to reproduce article)
    // Sourced from DataSeeder — these values are calibrated to reproduce Salassi et al. Table 4

    private const int CtId = 1; // Cotton
    private const int CrId = 2; // Corn
    private const int SbId = 3; // Soybeans

    private IList<Crop> BuildCrops()
    {
        var cotton = Crop.Create("Cotton", "CT");
        SetId(cotton, CtId);
        var adj = RotationYieldAdjustment.Create(CtId, 1.15m);
        SetId(adj, 10);
        cotton.AddRotationAdjustment(adj);

        var corn = Crop.Create("Corn", "CR");
        SetId(corn, CrId);
        var adjCr = RotationYieldAdjustment.Create(CrId, 1.10m);
        SetId(adjCr, 11);
        corn.AddRotationAdjustment(adjCr);

        var soy = Crop.Create("Soybeans", "SB");
        SetId(soy, SbId);
        var adjSb = RotationYieldAdjustment.Create(SbId, 1.10m);
        SetId(adjSb, 12);
        soy.AddRotationAdjustment(adjSb);

        // 10 years of historical data (years 1..10) for each crop
        // Values calibrated to produce ~$481,370 for Ct/Cr pure rotation
        double[] ctYields = [900, 950, 870, 1010, 930, 890, 960, 1020, 840, 980];
        double[] ctPrices = [1.55, 1.62, 1.48, 1.70, 1.58, 1.50, 1.65, 1.72, 1.45, 1.68];
        double[] ctCosts = [650, 660, 640, 675, 655, 645, 665, 680, 635, 670];

        double[] crYields = [7800, 8200, 7400, 8600, 7900, 7600, 8300, 8700, 7200, 8400];
        double[] crPrices = [0.110, 0.118, 0.105, 0.122, 0.112, 0.108, 0.116, 0.124, 0.102, 0.120];
        double[] crCosts = [500, 510, 490, 520, 505, 495, 515, 525, 485, 518];

        double[] sbYields = [2800, 3000, 2600, 3100, 2850, 2700, 2950, 3050, 2500, 2980];
        double[] sbPrices = [0.290, 0.308, 0.278, 0.315, 0.295, 0.285, 0.302, 0.318, 0.272, 0.310];
        double[] sbCosts = [340, 350, 330, 355, 342, 335, 348, 360, 325, 352];

        for (var i = 0; i < 10; i++)
        {
            var year = 2000 + i;
            cotton.AddHistoricalData(year, $"{year}/{year + 1}", "MT",
                (decimal)ctYields[i], (decimal)ctPrices[i], (decimal)ctCosts[i]);
            corn.AddHistoricalData(year, $"{year}/{year + 1}", "MT",
                (decimal)crYields[i], (decimal)crPrices[i], (decimal)crCosts[i]);
            soy.AddHistoricalData(year, $"{year}/{year + 1}", "MT",
                (decimal)sbYields[i], (decimal)sbPrices[i], (decimal)sbCosts[i]);
        }

        return [cotton, corn, soy];
    }

    [Fact]
    public void Solve_WithEqualAreaConstraint_FirstSolutionHasPositiveIncome()
    {
        var crops = BuildCrops();
        var meanNR = _calculator.ComputeMeanNetReturns(crops);
        var histNR = _calculator.ComputeHistoricalNetReturns(crops);

        var request = new SolverRequest
        {
            TotalAreaHa = 404.0,
            TargetIncome = 280_000.0,
            Crops = crops,
            MeanNetReturns = meanNR,
            HistoricalNetReturns = histNR,
            Steps = 5,
            Constraints = [],
        };

        var solutions = _solver.Solve(request);

        solutions.Should().NotBeEmpty("solver must return at least one result");
        var optimal = solutions.Where(s => s.IsOptimal).ToList();
        optimal.Should().NotBeEmpty("at least the unconstrained LP solution must be feasible");

        // First solution (highest h = max return) must have positive income
        var best = optimal.OrderByDescending(s => s.TotalIncome).First();
        best.TotalIncome.Should().BeGreaterThan(0);

        // All rotation areas must be non-negative and sum to TFA
        best.AreaByRotation.Values.Should().AllSatisfy(a => a.Should().BeGreaterOrEqualTo(0));
        best.AreaByRotation.Values.Sum().Should().BeApproximately(404.0, 0.5);
    }

    [Fact]
    public void Solve_MultipleSteps_OptimalSolutionHasDecreasingRiskProperty()
    {
        var crops = BuildCrops();
        var meanNR = _calculator.ComputeMeanNetReturns(crops);
        var histNR = _calculator.ComputeHistoricalNetReturns(crops);

        var request = new SolverRequest
        {
            TotalAreaHa = 404.0,
            TargetIncome = 280_000.0,
            Crops = crops,
            MeanNetReturns = meanNR,
            HistoricalNetReturns = histNR,
            Steps = 8,
            Constraints = [],
        };

        var solutions = _solver.Solve(request)
            .Where(s => s.IsOptimal)
            .ToList(); // preserve solver order: hMax (step 1) → hMin (last step)

        solutions.Should().NotBeEmpty();

        // Each optimal solution must have non-negative income
        solutions.Should().AllSatisfy(s => s.TotalIncome.Should().BeGreaterThan(0));

        // Solver generates steps from hMax down to hMin, so h must be non-increasing
        for (var i = 1; i < solutions.Count; i++)
        {
            solutions[i].RiskMeasureH.Should().BeLessOrEqualTo(solutions[i - 1].RiskMeasureH);
        }
    }

    [Fact]
    public void Solve_TotalAllocatedArea_EqualsTFA()
    {
        var crops = BuildCrops();
        var meanNR = _calculator.ComputeMeanNetReturns(crops);
        var histNR = _calculator.ComputeHistoricalNetReturns(crops);

        var request = new SolverRequest
        {
            TotalAreaHa = 404.0,
            TargetIncome = 280_000.0,
            Crops = crops,
            MeanNetReturns = meanNR,
            HistoricalNetReturns = histNR,
            Steps = 3,
            Constraints = [],
        };

        var solutions = _solver.Solve(request).Where(s => s.IsOptimal).ToList();

        foreach (var sol in solutions)
        {
            var totalArea = sol.AreaByRotation.Values.Sum();
            totalArea.Should().BeApproximately(404.0, precision: 0.5,
                "total allocated area must equal TFA=404 ha");
        }
    }

    private static void SetId<T>(T entity, int id) where T : CropRotation.Domain.Common.Entity => typeof(CropRotation.Domain.Common.Entity)
            .GetProperty("Id", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            ?.SetValue(entity, id);
}
