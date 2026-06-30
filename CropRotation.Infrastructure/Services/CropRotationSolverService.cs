using CropRotation.Domain.Aggregates.Optimizations;
using CropRotation.Domain.Interfaces.Services;
using Google.OrTools.LinearSolver;
using Microsoft.Extensions.Logging;

namespace CropRotation.Infrastructure.Services;

/// <summary>
/// Implements the Target MOTAD crop rotation model (Tauer, 1983; Salassi et al., 2013)
/// using Google OR-Tools GLOP (Simplex LP solver).
///
/// Mathematical model overview:
///   - Decision variables: x[i,j] = area (ha) of crop i in year 1 followed by crop j in year 2
///   - Auxiliary variables: Y[k] = income shortfall below target T in historical year k (≥ 0)
///   - Objective: maximize Σ NR_avg[i,j] * x[i,j]                              (Eq. 1)
///   - Supply:    Σ_{i,j} x[i,j] = TFA                                          (Eq. 2)
///   - Transship: x[i,j] = x[j,i]  ∀ i≠j                                       (Eq. 3/5)
///   - Risk:      Σ NR_hist[i,j,k] * x[i,j] + Y[k] ≥ T   ∀ k                   (Eq. 8)
///   - Risk RHS:  (1/m) Σ Y[k] ≤ h                                              (Eq. 9)
///   - h varied parametrically from hMax → 0 to generate the efficient frontier
/// </summary>
public class CropRotationSolverService(ILogger<CropRotationSolverService> logger) : ICropRotationSolver
{
    public IList<SolverSolutionPoint> Solve(SolverRequest request)
    {
        var hValues = GenerateRiskSteps(request, out var hMax);
        var results = new List<SolverSolutionPoint>();

        logger.LogInformation(
            "Starting Target MOTAD optimization: {Crops} crops, TFA={TFA} ha, T={T}, {Steps} risk steps, hMax={HMax:F0}",
            request.Crops.Count, request.TotalAreaHa, request.TargetIncome, request.Steps, hMax);

        for (var i = 0; i < hValues.Count; i++)
        {
            var h = hValues[i];
            var point = SolveForRisk(request, h, i + 1);
            results.Add(point);

            if (point.IsOptimal)
            {
                logger.LogDebug("Solution {N}: h={H:F0}, income={Inc:F0}", i + 1, h, point.TotalIncome);
            }
            else
            {
                logger.LogWarning("No optimal solution found for h={H:F0}", h);
            }
        }

        logger.LogInformation("Optimization complete. {Count} feasible solutions on the efficient frontier.",
            results.Count(r => r.IsOptimal));

        return results;
    }

    private SolverSolutionPoint SolveForRisk(SolverRequest request, double riskLevel, int solutionNumber)
    {
        using var solver = Solver.CreateSolver("GLOP");

        var crops = request.Crops;
        var cropsCount = crops.Count;
        var historicalYearsCount = GetHistoricalYears(request).Count;
        var totalFarmArea = request.TotalAreaHa;
        var targetIncome = request.TargetIncome;

        // 
        // 1. Decision variables: x[i,j] ≥ 0   (n² variables, one per rotation pair)
        // 
        var x = new Dictionary<(int i, int j), Variable>();

        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                var name = $"x_{ci.Code}_{cj.Code}";
                x[(ci.Id, cj.Id)] = solver.MakeNumVar(0, double.PositiveInfinity, name);
            }
        }

        // 
        // 2. Risk deviation variables: Y[k] ≥ 0  (one per historical year)
        // 
        var years = GetHistoricalYears(request);
        var glopVariableMap = new Dictionary<int, Variable>();

        foreach (var year in years)
        {
            glopVariableMap[year] = solver.MakeNumVar(0, double.PositiveInfinity, $"Y_{year}");
        }

        //
        // 3. Objective: maximize Σ NR_avg[i,j] * x[i,j]                (Eq. 1)
        //
        var objective = solver.Objective();
        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                var key = (ci.Id, cj.Id);
                var nr = request.MeanNetReturns.TryGetValue(key, out var v) ? v : 0;
                objective.SetCoefficient(x[key], nr);
            }
        }

        objective.SetMaximization();

        // 
        // 4. Supply constraint: Σ_{i,j} x[i,j] = TFA                   (Eq. 2)
        // 
        var supply = solver.MakeConstraint(totalFarmArea, totalFarmArea, "supply");
        foreach (var v in x.Values)
        {
            supply.SetCoefficient(v, 1);
        }

        //
        // 5. Transshipment: x[i,j] = x[j,i] ∀ i≠j  (Eq. 3)
        //
        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                if (ci.Id >= cj.Id)
                {
                    continue;
                }

                var c = solver.MakeConstraint(0, 0, $"transship_{ci.Code}_{cj.Code}");
                c.SetCoefficient(x[(ci.Id, cj.Id)], 1);
                c.SetCoefficient(x[(cj.Id, ci.Id)], -1);
            }
        }

        //
        // 6. Risk constraints: Σ NR_hist[i,j,k] * x[i,j] + Y[k] ≥ T  (Eq. 8)
        //
        foreach (var year in years)
        {
            var rc = solver.MakeConstraint(targetIncome, double.PositiveInfinity, $"risk_{year}");
            foreach (var ci in crops)
            {
                foreach (var cj in crops)
                {
                    var key = (ci.Id, cj.Id, year);
                    var nr = request.HistoricalNetReturns.TryGetValue(key, out var v) ? v : 0;
                    rc.SetCoefficient(x[(ci.Id, cj.Id)], nr);
                }
            }

            rc.SetCoefficient(glopVariableMap[year], 1);
        }

        // 
        // 7. Risk bound: (1/m) Σ Y[k] ≤ h                              (Eq. 9)
        // 
        var riskBound = solver.MakeConstraint(0, riskLevel, "risk_bound");
        foreach (var yk in glopVariableMap.Values)
        {
            riskBound.SetCoefficient(yk, 1.0 / historicalYearsCount);
        }

        // 
        // 8. Side constraints (Eq. 6 & 7) — from RotationConstraint list
        // 
        ApplySideConstraints(solver, x, crops, request.Constraints);

        // 
        // 9. Solve
        // 
        var status = solver.Solve();

        if (status != Solver.ResultStatus.OPTIMAL)
        {
            return new SolverSolutionPoint
            {
                SolutionNumber = solutionNumber,
                RiskMeasureH = riskLevel,
                IsOptimal = false,
                AreaByRotation = [],
            };
        }

        // 
        // 10. Extract solution
        // 
        var area = new Dictionary<(int, int), double>();
        var totalIncome = 0.0;

        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                var key = (ci.Id, cj.Id);
                var ha = x[key].SolutionValue();
                area[key] = ha;

                var nr = request.MeanNetReturns.TryGetValue(key, out var v) ? v : 0;
                totalIncome += ha * nr;
            }
        }

        return new SolverSolutionPoint
        {
            SolutionNumber = solutionNumber,
            RiskMeasureH = riskLevel,
            TotalIncome = totalIncome,
            AreaByRotation = area,
            IsOptimal = true,
        };
    }

    private static void ApplySideConstraints(
        Solver solver,
        Dictionary<(int i, int j), Variable> x,
        IList<Domain.Aggregates.Crops.Crop> crops,
        IList<RotationConstraint> constraints)
    {
        foreach (var c in constraints.Where(c => c.IsActive))
        {
            switch (c.Type)
            {
                case ConstraintType.MinTotalAreaPerCrop when c.CropId.HasValue:
                    {
                        var sc = solver.MakeConstraint((double)c.Value, double.PositiveInfinity, $"min_crop_{c.CropId}");
                        foreach (var cj in crops)
                        {
                            var key = (c.CropId.Value, cj.Id);
                            if (x.ContainsKey(key))
                            {
                                sc.SetCoefficient(x[key], 1);
                            }
                        }
                        break;
                    }
                case ConstraintType.NoMonoculture:
                    {
                        foreach (var crop in crops)
                        {
                            var key = (crop.Id, crop.Id);
                            if (x.TryGetValue(key, out var diagVar))
                            {
                                diagVar.SetUb(0.0);
                            }
                        }
                        break;
                    }
            }
        }
    }

    /// <summary>
    /// Determines hMax by solving the unconstrained LP (no risk bound),
    /// then generates Steps evenly-spaced h values from hMax down to 0.
    /// </summary>
    private List<double> GenerateRiskSteps(SolverRequest request, out double hMax)
    {
        hMax = ComputeHMax(request);

        var steps = new List<double>(request.Steps);
        for (var i = 0; i < request.Steps; i++)
        {
            var fraction = 1.0 - (double)i / (request.Steps - 1);
            steps.Add(hMax * fraction);
        }

        return steps;
    }

    /// <summary>
    /// hMax = value of Σ p_k * Y_k in the unconstrained LP solution (no risk bound).
    /// This is the maximum level of income risk and corresponds to the pure LP optimum.
    /// </summary>
    private double ComputeHMax(SolverRequest request)
    {
        using var solver = Solver.CreateSolver("GLOP");
        var crops = request.Crops;
        var years = GetHistoricalYears(request);
        var m = years.Count;
        var tfa = request.TotalAreaHa;
        var x = new Dictionary<(int, int), Variable>();

        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                x[(ci.Id, cj.Id)] = solver.MakeNumVar(0, double.PositiveInfinity, $"x_{ci.Id}_{cj.Id}");
            }
        }

        var y = new Dictionary<int, Variable>();

        foreach (var year in years)
        {
            y[year] = solver.MakeNumVar(0, double.PositiveInfinity, $"Y_{year}");
        }

        var obj = solver.Objective();

        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                var key = (ci.Id, cj.Id);
                obj.SetCoefficient(x[key], request.MeanNetReturns.TryGetValue(key, out var v) ? v : 0);
            }
        }

        obj.SetMaximization();

        var supply = solver.MakeConstraint(tfa, tfa);

        foreach (var v in x.Values)
        {
            supply.SetCoefficient(v, 1);
        }

        foreach (var ci in crops)
        {
            foreach (var cj in crops)
            {
                if (ci.Id >= cj.Id)
                {
                    continue;
                }

                var c = solver.MakeConstraint(0, 0);

                c.SetCoefficient(x[(ci.Id, cj.Id)], 1);
                c.SetCoefficient(x[(cj.Id, ci.Id)], -1);
            }
        }

        foreach (var year in years)
        {
            var rc = solver.MakeConstraint(request.TargetIncome, double.PositiveInfinity);
            foreach (var ci in crops)
            {
                foreach (var cj in crops)
                {
                    var key = (ci.Id, cj.Id, year);
                    rc.SetCoefficient(x[(ci.Id, cj.Id)],
                        request.HistoricalNetReturns.TryGetValue(key, out var v) ? v : 0);
                }
            }

            rc.SetCoefficient(y[year], 1);
        }

        ApplySideConstraints(solver, x, crops, request.Constraints);

        if (solver.Solve() != Solver.ResultStatus.OPTIMAL)
        {
            return 0;
        }

        double hMax = 0;

        var values = y.Select(s => s.Value.SolutionValue()).ToList();

        foreach (var year in years)
        {
            hMax += 1.0 / m * y[year].SolutionValue();
        }

        return hMax;
    }

    private static List<int> GetHistoricalYears(SolverRequest request) =>
        request.HistoricalNetReturns.Keys
            .Select(k => k.year)
            .Distinct()
            .OrderBy(y => y)
            .ToList();
}
