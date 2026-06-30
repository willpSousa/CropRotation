using CropRotation.Domain.Aggregates.Farms;
using CropRotation.Domain.Common;
using CropRotation.Domain.Events;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Optimizations;

public enum OptimizationStatus { Pending, Running, Completed, Failed, InsufficientData }

/// <summary>
/// Aggregate root representing a single execution of the Target MOTAD optimization model.
/// Holds the configuration, constraints, and all Pareto-optimal solutions on the efficient frontier.
/// </summary>
public class OptimizationRun : AggregateRoot
{
    private readonly List<OptimizationSolution> _solutions = [];
    private readonly List<RotationConstraint> _constraints = [];

    public int FarmId { get; private set; }
    public Farm? Farm { get; private set; }
    public string Name { get; private set; } = default;

    /// <summary>Whole-farm 2-year net income target (T in Eq. 8). In dollars.</summary>
    public decimal TargetIncome { get; private set; }

    /// <summary>Number of points to compute on the efficient frontier (parametric variation of h).</summary>
    public int RiskSteps { get; private set; }

    /// <summary>IDs of crops to include in this optimization run.</summary>
    public List<int> CropIds { get; private set; } = [];

    public OptimizationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? Notes { get; private set; }

    public IList<OptimizationSolution> Solutions => _solutions.AsReadOnly();
    public IList<RotationConstraint> Constraints => _constraints.AsReadOnly();

    protected OptimizationRun() { }

    public static OptimizationRun Create(
        int farmId, string name, decimal targetIncome,
        IEnumerable<int> cropIds, int riskSteps = 10, string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Optimization run name cannot be empty.");
        }

        if (targetIncome <= 0)
        {
            throw new DomainException("Target income must be positive.");
        }

        if (riskSteps < 2)
        {
            throw new DomainException("At least 2 risk steps are required to build an efficient frontier.");
        }

        var ids = cropIds.ToList();
        if (ids.Count < 2)
        {
            throw new DomainException("At least 2 crops are required for a rotation model.");
        }

        return new OptimizationRun
        {
            FarmId = farmId,
            Name = name.Trim(),
            TargetIncome = targetIncome,
            RiskSteps = riskSteps,
            CropIds = ids,
            Notes = notes?.Trim(),
            Status = OptimizationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AddConstraint(RotationConstraint constraint) => _constraints.Add(constraint);

    public void MarkRunning()
    {
        if (Status is not OptimizationStatus.Pending and not OptimizationStatus.InsufficientData)
        {
            throw new DomainException($"Cannot start run with status '{Status}'.");
        }

        Status = OptimizationStatus.Running;
    }

    public void MarkInsufficientData(string reason)
    {
        Status = OptimizationStatus.InsufficientData;
        ErrorMessage = reason;
        CompletedAt = DateTime.UtcNow;
    }

    public void Complete(IEnumerable<OptimizationSolution> solutions)
    {
        if (Status != OptimizationStatus.Running)
        {
            throw new DomainException($"Cannot complete run with status '{Status}'.");
        }

        _solutions.Clear();
        _solutions.AddRange(solutions);

        Status = OptimizationStatus.Completed;
        CompletedAt = DateTime.UtcNow;

        AddDomainEvent(new OptimizationCompletedEvent(Id, _solutions.Count));
    }

    public void Fail(string errorMessage)
    {
        Status = OptimizationStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }

    public OptimizationSolution? GetBestByReturn() =>
        _solutions.OrderByDescending(s => s.TotalIncome).FirstOrDefault();

    public OptimizationSolution? GetLowestRisk() =>
        _solutions.OrderBy(s => s.RiskMeasureH).FirstOrDefault();
}
