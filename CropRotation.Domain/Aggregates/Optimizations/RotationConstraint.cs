using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Optimizations;

public enum ConstraintType
{
    /// <summary>Sum_j x_{i,1,j} >= Value — minimum total area for a crop in year 1 (Eq. 7).</summary>
    MinTotalAreaPerCrop,

    /// <summary>x_{i,i} = 0 ∀ i — prohibits planting the same crop in both years of the rotation.</summary>
    NoMonoculture
}

/// <summary>
/// A configurable side constraint on the crop rotation optimization.
/// Maps to Equations (5), (6), and (7) in the article.
/// </summary>
public class RotationConstraint : Entity
{
    public int OptimizationRunId { get; private set; }
    public ConstraintType Type { get; private set; }

    /// <summary>For rotation-specific constraints (Eq. 6): crop in year 1.</summary>
    public int? CropYear1Id { get; private set; }

    /// <summary>For rotation-specific constraints (Eq. 6): crop in year 2.</summary>
    public int? CropYear2Id { get; private set; }

    /// <summary>For crop-total constraints (Eq. 7): the crop being constrained.</summary>
    public int? CropId { get; private set; }

    /// <summary>The RHS value (ha).</summary>
    public decimal Value { get; private set; }

    public bool IsActive { get; private set; }

    protected RotationConstraint() { }

    public static RotationConstraint CreateNoMonoculture(int runId) =>
        new() { OptimizationRunId = runId, Type = ConstraintType.NoMonoculture, IsActive = true };

    public static RotationConstraint CreateMinTotalAreaPerCrop(int runId, int cropId, decimal valueHa)
    {
        if (valueHa <= 0)
        {
            throw new DomainException("Constraint value must be positive.");
        }

        return new RotationConstraint
        {
            OptimizationRunId = runId,
            Type = ConstraintType.MinTotalAreaPerCrop,
            CropId = cropId,
            Value = valueHa,
            IsActive = true
        };
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
