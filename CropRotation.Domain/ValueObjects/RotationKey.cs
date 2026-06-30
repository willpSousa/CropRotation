using CropRotation.Domain.Common;
using CropRotation.Domain.Exceptions;

namespace CropRotation.Domain.ValueObjects;

/// <summary>
/// Identifies a 2-year crop rotation: crop planted in year 1 followed by crop in year 2.
/// Corresponds to x_{i,1,j} / x_{j,2,i} in the Target MOTAD model.
/// </summary>
public sealed class RotationKey : ValueObject
{
    public int CropYear1Id { get; }
    public int CropYear2Id { get; }

    private RotationKey(int cropYear1Id, int cropYear2Id)
    {
        CropYear1Id = cropYear1Id;
        CropYear2Id = cropYear2Id;
    }

    public static RotationKey Of(int cropYear1Id, int cropYear2Id)
    {
        if (cropYear1Id <= 0 || cropYear2Id <= 0)
        {
            throw new DomainException("Crop IDs must be positive.");
        }

        return new RotationKey(cropYear1Id, cropYear2Id);
    }

    /// <summary>Returns the reverse rotation (year2 crop → year1 crop).</summary>
    public RotationKey Reverse() => new(CropYear2Id, CropYear1Id);

    public bool IsMonoculture => CropYear1Id == CropYear2Id;

    public override string ToString() => $"({CropYear1Id}→{CropYear2Id})";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return CropYear1Id;
        yield return CropYear2Id;
    }
}
