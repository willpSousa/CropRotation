using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.Aggregates.Crops;

/// <summary>
/// Defines the yield adjustment when a crop follows a specific preceding crop in rotation.
/// When PrecedingCropId is null, the adjustment applies to ALL non-monoculture rotations.
/// </summary>
public class RotationYieldAdjustment : Entity
{
    public int FollowingCropId { get; private set; }

    /// <summary>Null means this adjustment applies when following any different crop.</summary>
    public int? PrecedingCropId { get; private set; }

    /// <summary>
    /// Multiplier applied to base yield when in rotation (e.g., 1.15 = 15% increase).
    /// </summary>
    public decimal YieldFactor { get; private set; }

    protected RotationYieldAdjustment() { }

    public void Update(decimal yieldFactor)
    {
        if (yieldFactor <= 0)
            throw new DomainException("Yield factor must be positive.");

        YieldFactor = yieldFactor;
    }

    public static RotationYieldAdjustment Create(
        int followingCropId, decimal yieldFactor, int? precedingCropId = null)
    {
        if (yieldFactor <= 0)
            throw new DomainException("Yield factor must be positive.");

        return new RotationYieldAdjustment
        {
            FollowingCropId = followingCropId,
            PrecedingCropId = precedingCropId,
            YieldFactor = yieldFactor
        };
    }
}
